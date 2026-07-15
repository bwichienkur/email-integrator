using EDDY.IS.EmailMarketingIntegrator.Core.DTO;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.Responses;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using EDDY.IS.EmailMarketingIntegrator.Core.Exceptions;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services
{
    public class CorrespondentService : ICorrespondentService
    {
        private readonly ILeadService _leadService;
        private readonly IExternalIntegrationService _externalIntegrationService;
        private readonly IActiveCampaignService _activeCampaignService;
        private readonly ICorrespondentRepository _correspondentRepository;
        private readonly ILoggingService _loggingService;
        private readonly IExternalIntegrationListService _listService;
        private readonly IEventGridService _eventGridService;

        public CorrespondentService(ILeadService leadService, IExternalIntegrationService externalIntegrationService, IActiveCampaignService activeCampaignService, ICorrespondentRepository correspondentRepository, ILoggingService loggingService, IExternalIntegrationListService listService, IEventGridService eventGridService)
        {
            _leadService = leadService;
            _externalIntegrationService = externalIntegrationService;
            _activeCampaignService = activeCampaignService;
            _correspondentRepository = correspondentRepository;
            _loggingService = loggingService;
            _listService = listService;
            _eventGridService = eventGridService;
        }

        public bool CreateCorrespondent(ISLeadEvent correspondentCreateEvent)
        {
            bool successful = false;

            if (correspondentCreateEvent is null)
                throw new ArgumentNullException(nameof(correspondentCreateEvent));
            else if (correspondentCreateEvent.Data is null)
                throw new EventDataMissingException();

            var isLeadId = correspondentCreateEvent.Data.ISLeadId;
            Lead lead = _leadService.GetLeadByISLeadId(isLeadId);

            int externalIntegrationId = GetExternalIntegrationId(lead.InstitutionId);
            if (externalIntegrationId > 0)
            {
                bool subscribeExistingEmail = false;
                int contactId = _activeCampaignService.CreateContact(lead, out subscribeExistingEmail);
                if (contactId > 0)
                {
                    int correspondentId = CreateCorrespondent(externalIntegrationId, contactId, lead.LeadId);
                    successful = correspondentId > 0;

                    if (successful)
                    {
                        _eventGridService.PushEvent(EventGridTopics.CorrespondentTopic, EventGridEventTypes.CorrespondentCreated, new { CorrespondentId = correspondentId });
                    }
                } 
            }

            return successful;
        }

        private int GetExternalIntegrationId(int institutionid)
        {
            var externalIntegration = _externalIntegrationService.GetExternalIntegrationByInstitutionId(institutionid);
            return externalIntegration?.ExternalIntegrationId ?? -1;
        }

        private int CreateCorrespondent(int externalIntegrationId, int contactId, long leadId)
        {
            var correspondent = new Correspondent
            {
                ExternalIntegrationId = externalIntegrationId,
                ExternalCorrespondentId = contactId,
                LeadId = leadId
            };

            int correspondentId = _correspondentRepository.CreateCorrespondent(correspondent);
            LogMessage(correspondentId > 0, nameof(CreateCorrespondent), $"ContactId: {contactId}", $"LeadId: {leadId}");

            return correspondentId;
        }


        public bool StageCorrespondentSubscriptions(CorrespondentEvent correspondentEvent)
        {
            if (correspondentEvent is null)
                throw new ArgumentNullException(nameof(correspondentEvent));
            else if (correspondentEvent.Data is null)
                throw new EventDataMissingException();

            int correspondentId = correspondentEvent.Data.CorrespondentId;
            var correspondent = GetCorrespondent(correspondentId);
            IEnumerable<ExternalIntegrationList> lists = _listService.GetExternalIntegrationLists(correspondent.ExternalIntegrationId);

            int eventsPushed = 0;
            foreach (var list in lists)
            {
                bool eventPushed = _eventGridService.PushEvent(EventGridTopics.ListTopic, EventGridEventTypes.ListSubscriptionStaged, new { CorrespondentId = correspondentId, ListId = list.ExternalListId });
                
                if (eventPushed)
                {
                    eventsPushed++;
                    _loggingService.LogMessage(LogCategory.Info, $"Staged List, ExternalListId: {list.ExternalListId}");
                }
                else
                {
                    _loggingService.LogMessage(LogCategory.Error, $"Failed To Stage List, ExternalListId: {list.ExternalListId}");
                }
            }


            return eventsPushed == lists.Count();
        }


        public bool AddCorrespondentToList(ListSubscriptionStagedEvent listSubscriptionStagedEvent)
        {
            if (listSubscriptionStagedEvent is null)
                throw new ArgumentNullException(nameof(listSubscriptionStagedEvent));
            else if (listSubscriptionStagedEvent.Data is null)
                throw new EventDataMissingException();

            Correspondent correspondent = GetCorrespondent(listSubscriptionStagedEvent.Data.CorrespondentId);
            bool successful = AddCorrespondentToList(correspondent.ExternalIntegrationId, correspondent.ExternalCorrespondentId, listSubscriptionStagedEvent.Data.ListId);

            if (successful)
            {
                _eventGridService.PushEvent(EventGridTopics.ListTopic, EventGridEventTypes.SubscribedToList, new { CorrespondentId = listSubscriptionStagedEvent.Data.CorrespondentId });
            }

            return successful;
        }

        private Correspondent GetCorrespondent(int correspondentId)
        {
            Correspondent correspondent = _correspondentRepository.GetCorrespondent(correspondentId);

            if (correspondent is null)
                throw new CorrespondentNotFoundException($"Correspondent Not Found, CorrespondentId: {correspondentId}");

            return correspondent;
        }

        private bool AddCorrespondentToList(int externalIntegrationId, int externalCorrespondentId, int listId)
        {
            bool successful = _activeCampaignService.AddContactToList(externalIntegrationId, externalCorrespondentId, listId);
            LogMessage(successful, nameof(AddCorrespondentToList), $"ExternalCorrespondentId: {externalCorrespondentId}", $"ListId: {listId}");

            return successful;
        }


        public bool StageCorrespondentCustomFieldValues(SubscribedToListEvent subscribedToListEvent)
        {
            if (subscribedToListEvent is null)
                throw new ArgumentNullException(nameof(subscribedToListEvent));
            else if (subscribedToListEvent.Data is null)
                throw new EventDataMissingException();

            var correspondent = GetCorrespondent(subscribedToListEvent.Data.CorrespondentId);
            var fieldValues = _activeCampaignService.GetCustomFieldValues(correspondent);

            int eventsPushed = 0;
            if (fieldValues != null)
            {
                foreach (var fieldValue in fieldValues)
                {
                    var eventData = new { ExternalIntegrationId = correspondent.ExternalIntegrationId, ExternalCorrespondentId = correspondent.ExternalCorrespondentId, FieldId = fieldValue.Field, Value = fieldValue.Value };
                    bool eventPushed = _eventGridService.PushEvent(EventGridTopics.CustomFieldValueTopic, EventGridEventTypes.CustomFieldValueStaged, eventData);

                    if (eventPushed)
                    {
                        eventsPushed++;
                        _loggingService.LogMessage(LogCategory.Info, $"Staged CustomFieldValue, CorrespondentId: {correspondent.CorrespondentId}, FieldId: {fieldValue.Field}");
                    }
                    else
                    {
                        _loggingService.LogMessage(LogCategory.Error, $"Failed To Stage List, CorrespondentId: {correspondent.CorrespondentId}, FieldId: {fieldValue.Field}");
                    }

                }
            }

            return eventsPushed == fieldValues.Count();
        }


        public bool SetCorrespondentCustomFieldValue(CustomFieldValueStagedEvent setCustomFieldValueEvent)
        {
            if (setCustomFieldValueEvent is null)
                throw new ArgumentNullException(nameof(setCustomFieldValueEvent));
            else if (setCustomFieldValueEvent.Data is null)
                throw new EventDataMissingException();

            var customFieldValue = new ActiveCampaignCustomFieldValue
            {
                Contact = setCustomFieldValueEvent.Data.ExternalCorrespondentId.ToString(),
                Field = setCustomFieldValueEvent.Data.FieldId,
                Value = setCustomFieldValueEvent.Data.Value
            };

            bool successful = _activeCampaignService.SetCustomFieldValue(setCustomFieldValueEvent.Data.ExternalIntegrationId, customFieldValue);
            
            return successful;
        }

        private void LogMessage(bool successful, string methodName, params object[] args)
        {
            string baseMessage = $"{{0}} {methodName}, {string.Join(", ", args)}";
            if (successful)
                _loggingService.LogMessage(LogCategory.Info, string.Format(baseMessage, "Successful"));
            else
                _loggingService.LogMessage(LogCategory.Error, string.Format(baseMessage, "Unsuccessful"));
        }

    }
}

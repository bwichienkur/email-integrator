using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services
{
    public class ExternalCorrespondentCreationService : IExternalCorrespondentCreationService
    {
        private readonly ILeadService _leadService;
        private readonly IExternalIntegrationService _externalIntegrationService;
        private readonly IActiveCampaignService _activeCampaignService;
        private readonly ILoggingService _loggingService;
        private readonly IEventGridService _eventGridService;

        public ExternalCorrespondentCreationService(ILeadService leadService, IExternalIntegrationService externalIntegrationService, IActiveCampaignService activeCampaignService, ILoggingService loggingService, IEventGridService eventGridService)
        {
            _leadService = leadService;
            _externalIntegrationService = externalIntegrationService;
            _activeCampaignService = activeCampaignService;
            _loggingService = loggingService;
            _eventGridService = eventGridService;
        }

        public bool CreateExternalCorrespondent(LeadDeliveredEvent leadDeliveredEvent)
        {
            bool successful = false;

            if (leadDeliveredEvent?.Data is null)
            {
                string eventJson = JsonConvert.SerializeObject(leadDeliveredEvent);
                throw new ArgumentNullException(nameof(leadDeliveredEvent), $"Event or Event Data is null, Event: {eventJson}");
            }

            var isLeadId = leadDeliveredEvent.Data.ISLeadId;
            Lead lead = _leadService.GetLeadByISLeadId(isLeadId);

            IExternalIntegration externalIntegration = _externalIntegrationService.GetExternalIntegrationByInstitutionId(lead.InstitutionId);

            if (externalIntegration != null)
            {
                bool subscribeExistingLead = false; 
                int externalCorrespondentId = _activeCampaignService.CreateContact(lead, out subscribeExistingLead);
                if (externalCorrespondentId > 0)
                {
                    successful = true;
                    PushEvent(externalCorrespondentId, lead.LeadId, externalIntegration.ExternalIntegrationId);
                }
                else if (subscribeExistingLead)
                {
                    successful = true;
                    //Get lead with the same email with a correspondent record
                    Correspondent existingCorrespondent = _leadService.GetLeadCorrespondentByInstitutionEmail(lead.InstitutionId, lead.Email);
                    PushSubscribeExistingLeadEvent(existingCorrespondent.CorrespondentId, 11);
                }
            }
            return successful;
        }
        
        private void PushEvent(int externalCorrespondentId, long leadId, int externalIntegrationId)
        {
            var eventData = new ExternalCorrespondentCreatedEventData
            {
                ExternalCorrespondentId = externalCorrespondentId,
                LeadId = leadId,
                ExternalIntegrationId = externalIntegrationId
            };

            _eventGridService.PushEvent(EventGridTopics.EmailMarketingIntegratorTopic, EventGridEventTypes.ExternalCorrespondentCreated, eventData);
        }

        private void PushSubscribeExistingLeadEvent(int correspondentId, int listId)
        {
            var eventData = new ListSubscriptionStagedEventData { CorrespondentId = correspondentId, ListId = listId };
            var pushedEvent = _eventGridService.PushEvent(EventGridTopics.EmailMarketingIntegratorTopic, EventGridEventTypes.ListSubscriptionStaged, eventData);
        }
    }
}

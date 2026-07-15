using EDDY.IS.EmailMarketingIntegrator.Core.DTO;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly IActiveCampaignService _activeCampaignService;
        private readonly IInternalCorrespondentRetrievalService _correspondentRetrievalService;
        private readonly ILoggingService _loggingService;
        private readonly IEventGridService _eventGridService;
        private readonly IExternalIntegrationService _externalIntegrationService;
        private readonly IExternalIntegrationListService _listService;

        public SubscriptionService(IActiveCampaignService activeCampaignService, IInternalCorrespondentRetrievalService correspondentRetrievalService, ILoggingService loggingService, IEventGridService eventGridService, IExternalIntegrationService externalIntegrationService, IExternalIntegrationListService listService)
        {
            _activeCampaignService = activeCampaignService;
            _correspondentRetrievalService = correspondentRetrievalService;
            _loggingService = loggingService;
            _eventGridService = eventGridService;
            _externalIntegrationService = externalIntegrationService;
            _listService = listService;
        }

        public bool SubscribeToList(ListSubscriptionStagedEvent listSubscriptionStagedEvent)
        {
            if (listSubscriptionStagedEvent?.Data is null)
            {
                string eventJson = JsonConvert.SerializeObject(listSubscriptionStagedEvent);
                throw new ArgumentNullException(nameof(listSubscriptionStagedEvent), $"Event or Event Data is null, Event: {eventJson}");
            }

            Correspondent correspondent = _correspondentRetrievalService.GetCorrespondent(listSubscriptionStagedEvent.Data.CorrespondentId);
            bool successful = _activeCampaignService.AddContactToList(correspondent.ExternalIntegrationId, correspondent.ExternalCorrespondentId, listSubscriptionStagedEvent.Data.ListId);

            return successful;
        }

        public bool UnsubscribeByEMSLeadId(UnsubscribeByEMSLeadIdEvent unsubscribeByEMSLeadIdEvent)
        {
            bool successful = true;

            if (unsubscribeByEMSLeadIdEvent?.Data is null)
            {
                string eventJson = JsonConvert.SerializeObject(unsubscribeByEMSLeadIdEvent);
                throw new ArgumentNullException(nameof(unsubscribeByEMSLeadIdEvent), $"Event or Event Data is null, Event: {eventJson}");
            }

            ExternalIntegrationLead lead = _externalIntegrationService.GetExternalIntegrationLead(unsubscribeByEMSLeadIdEvent.Data.EMSLeadId);

            if (lead != null && lead.CorrespondentId.HasValue && lead.CorrespondentId > 0)
            {
                //Get all the lists for the lead
                IEnumerable<ExternalIntegrationList> lists = _listService.GetExternalIntegrationLists(lead.ExternalIntegrationId.Value);

                successful = _activeCampaignService.RemoveContactFromList(lead.ExternalIntegrationId.Value, lead.ExternalCorrespondentId.Value, lists);
            }
           

            return successful;
        }
    }
}

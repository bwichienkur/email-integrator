using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services
{
    public class CustomFieldValueStagingService : ICustomFieldValueStagingService
    {
        private readonly IActiveCampaignService _activeCampaignService;
        private readonly IInternalCorrespondentRetrievalService _correspondentRetrievalService;
        private readonly ILoggingService _loggingService;
        private readonly IEventGridService _eventGridService;

        public CustomFieldValueStagingService(IActiveCampaignService activeCampaignService, IInternalCorrespondentRetrievalService correspondentRetrievalService, ILoggingService loggingService, IEventGridService eventGridService)
        {
            _activeCampaignService = activeCampaignService;
            _correspondentRetrievalService = correspondentRetrievalService;
            _loggingService = loggingService;
            _eventGridService = eventGridService;
        }

        public bool StageCustomFieldValues(InternalCorrespondentCreatedEvent correspondentCreatedEvent)
        {
            bool result = true;
            if (correspondentCreatedEvent?.Data is null)
            {
                string eventJson = JsonConvert.SerializeObject(correspondentCreatedEvent);
                throw new ArgumentNullException(nameof(correspondentCreatedEvent), $"Event or Event Data is null, Event: {eventJson}");
            }

            var correspondent = _correspondentRetrievalService.GetCorrespondent(correspondentCreatedEvent.Data.CorrespondentId);
            var fieldValues = _activeCampaignService.GetCustomFieldValues(correspondent);

            int eventsPushed = 0;
            if (fieldValues != null)
            {
                foreach (var fieldValue in fieldValues)
                {
                    var eventData = new CustomFieldValueStagedEventData { ExternalIntegrationId = correspondent.ExternalIntegrationId, ExternalCorrespondentId = correspondent.ExternalCorrespondentId, FieldId = fieldValue.Field, Value = fieldValue.Value };
                    bool eventPushed = _eventGridService.PushEvent(EventGridTopics.EmailMarketingIntegratorTopic, EventGridEventTypes.CustomFieldValueStaged, eventData);
                    eventsPushed = eventPushed ? eventsPushed + 1 : eventsPushed;
                }

                result = eventsPushed == fieldValues.Count();
            }


            return result;
        }
    }
}

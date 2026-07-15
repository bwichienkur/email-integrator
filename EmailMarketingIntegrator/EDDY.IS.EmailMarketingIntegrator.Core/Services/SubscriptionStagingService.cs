using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services
{
    public class SubscriptionStagingService : ISubscriptionStagingService
    {
        private readonly IExternalIntegrationListService _listService;
        private readonly IInternalCorrespondentRetrievalService _correspondentRetrievalService;
        private readonly ILoggingService _loggingService;
        private readonly IEventGridService _eventGridService;

        public SubscriptionStagingService(IExternalIntegrationListService listService, IInternalCorrespondentRetrievalService correspondentRetrievalService, ILoggingService loggingService, IEventGridService eventGridService)
        {
            _listService = listService;
            _correspondentRetrievalService = correspondentRetrievalService;
            _loggingService = loggingService;
            _eventGridService = eventGridService;
        }

        public bool StageSubscriptions(InternalCorrespondentCreatedEvent internalCorrespondentCreatedEvent)
        {
            if (internalCorrespondentCreatedEvent?.Data is null)
            {
                string eventJson = JsonConvert.SerializeObject(internalCorrespondentCreatedEvent);
                throw new ArgumentNullException(nameof(internalCorrespondentCreatedEvent), $"Event or Event Data is null, Event: {eventJson}");
            }

            Correspondent correspondent = _correspondentRetrievalService.GetCorrespondent(internalCorrespondentCreatedEvent.Data.CorrespondentId);
            IEnumerable<ExternalIntegrationList> lists = _listService.GetExternalIntegrationLists(correspondent.ExternalIntegrationId);

            int eventsPushed = PushEventForEachList(lists, internalCorrespondentCreatedEvent.Data.CorrespondentId);

            return eventsPushed == lists.Count();
        }

        private int PushEventForEachList(IEnumerable<ExternalIntegrationList> lists, int correspondentId)
        {
            int eventsPushed = 0;
            int length = lists?.Count() ?? 0;
            for (int i = 0; i < length; i++)
            {
                ExternalIntegrationList list = lists.ElementAt(i);
                var eventData = new ListSubscriptionStagedEventData { CorrespondentId = correspondentId, ListId = list.ExternalListId };
                var pushedEvent = _eventGridService.PushEvent(EventGridTopics.EmailMarketingIntegratorTopic, EventGridEventTypes.ListSubscriptionStaged, eventData);
                eventsPushed = pushedEvent ? eventsPushed + 1 : eventsPushed;
            }

            return eventsPushed;
        }
    }
}

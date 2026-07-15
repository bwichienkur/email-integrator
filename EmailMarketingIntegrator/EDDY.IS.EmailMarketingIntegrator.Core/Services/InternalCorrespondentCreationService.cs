using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services
{
    public class InternalCorrespondentCreationService : IInternalCorrespondentCreationService
    {
        private readonly ICorrespondentRepository _correspondentRepository;
        private readonly ILoggingService _loggingService;
        private readonly IEventGridService _eventGridService;

        public InternalCorrespondentCreationService(ICorrespondentRepository correspondentRepository, ILoggingService loggingService, IEventGridService eventGridService)
        {
            _correspondentRepository = correspondentRepository;
            _loggingService = loggingService;
            _eventGridService = eventGridService;
        }

        public bool CreateInternalCorrespondent(ExternalCorrespondentCreatedEvent externalCorrespondentCreatedEvent)
        {
            bool successful = false;

            ValidateEvent(externalCorrespondentCreatedEvent);

            Correspondent correspondent = BuildCorrespondent(externalCorrespondentCreatedEvent.Data);
            int correspondentId = _correspondentRepository.CreateCorrespondent(correspondent);

            if (correspondentId > 0)
            {
                successful = true;
                PushEvent(correspondentId);
            }

            LogMessage(successful, nameof(CreateInternalCorrespondent), $"CorrespondentId: {correspondentId}", $"LeadId: {externalCorrespondentCreatedEvent.Data.LeadId}");

            return successful;
        }

        public bool CreateEMSInternalCorrespondent(EMSExternalCorrespondentCreatedEvent externalCorrespondentCreatedEvent)
        {
            bool successful = false;

            ValidateEvent(externalCorrespondentCreatedEvent);

            Correspondent correspondent = BuildCorrespondent(externalCorrespondentCreatedEvent.Data);
            int correspondentId = _correspondentRepository.CreateCorrespondent(correspondent);

            if (correspondentId > 0)
            {
                successful = true;
                PushEMSEvent(correspondentId, externalCorrespondentCreatedEvent.Data.LeadId, externalCorrespondentCreatedEvent.Data.ExternalIntegrationId, externalCorrespondentCreatedEvent.Data.ExternalCorrespondentId);
            }

            LogMessage(successful, nameof(CreateEMSInternalCorrespondent), $"CorrespondentId: {correspondentId}", $"LeadId: {externalCorrespondentCreatedEvent.Data.LeadId}");

            return successful;
        }


        private void ValidateEvent(ExternalCorrespondentCreatedEvent externalCorrespondentCreatedEvent)
        {
            if (externalCorrespondentCreatedEvent?.Data is null)
            {
                string eventJson = JsonConvert.SerializeObject(externalCorrespondentCreatedEvent);
                throw new ArgumentNullException(nameof(externalCorrespondentCreatedEvent), $"Event or Event Data is null, Event: {eventJson}");
            }
        }

        private void ValidateEvent(EMSExternalCorrespondentCreatedEvent externalCorrespondentCreatedEvent)
        {
            if (externalCorrespondentCreatedEvent?.Data is null)
            {
                string eventJson = JsonConvert.SerializeObject(externalCorrespondentCreatedEvent);
                throw new ArgumentNullException(nameof(externalCorrespondentCreatedEvent), $"Event or Event Data is null, Event: {eventJson}");
            }
        }

        private Correspondent BuildCorrespondent(ExternalCorrespondentCreatedEventData eventData)
        {
            return new Correspondent
            {
                ExternalIntegrationId = eventData.ExternalIntegrationId,
                ExternalCorrespondentId = eventData.ExternalCorrespondentId,
                LeadId = eventData.LeadId
            };
        }
        private Correspondent BuildCorrespondent(EMSExternalCorrespondentCreatedEventData eventData)
        {
            return new Correspondent
            {
                ExternalIntegrationId = eventData.ExternalIntegrationId,
                ExternalCorrespondentId = eventData.ExternalCorrespondentId,
                LeadId = eventData.LeadId
            };
        }

        private void PushEvent(int correspondentId)
        {
            var eventData = new InternalCorrespondentCreatedEventData
            {
                CorrespondentId = correspondentId
            };

            _eventGridService.PushEvent(EventGridTopics.EmailMarketingIntegratorTopic, EventGridEventTypes.InternalCorrespondentCreated, eventData);
        }

        private void PushEMSEvent(int correspondentId, long leadId, int externalIntegrationId, int externalCorrespondentId)
        {
            var eventData = new EMSInternalCorrespondentCreatedEventData
            {
                CorrespondentId = correspondentId,
                ExternalIntegrationId = externalIntegrationId,
                EMSLeadId = leadId,
                ActionType = ActionType.Create
            };

            _eventGridService.PushEvent(EventGridTopics.EmailMarketingIntegratorTopic, EventGridEventTypes.EMSInternalCorrespondentCreated, eventData);
        }

        private void LogMessage(bool successful, string methodName, params object[] args)
        {
            string baseMessage = $"{methodName}: {{0}}, {string.Join(", ", args)}";
            if (successful)
                _loggingService.LogMessage(LogCategory.Info, string.Format(baseMessage, "Successful"));
            else
                _loggingService.LogMessage(LogCategory.Error, string.Format(baseMessage, "Unsuccessful"));
        }
    }
}

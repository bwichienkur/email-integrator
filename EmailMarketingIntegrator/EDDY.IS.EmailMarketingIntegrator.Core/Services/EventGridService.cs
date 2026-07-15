using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.Requests;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services
{
    public class EventGridService : IEventGridService
    {
        private readonly IExternalWebServiceRepository _externalWebServiceRepository;
        private readonly IConfigurationService _configurationService;
        private readonly ILoggingService _loggingService;

        public EventGridService(IExternalWebServiceRepository externalWebServiceRepository, IConfigurationService configurationService, ILoggingService loggingService)
        {
            _externalWebServiceRepository = externalWebServiceRepository;
            _configurationService = configurationService;
            _loggingService = loggingService;
        }

        public bool PushEvent(string eventTopic, string eventType, object eventData)
        {
            if (eventTopic is null)
                throw new ArgumentNullException(nameof(eventTopic));
            else if (eventType is null)
                throw new ArgumentNullException(nameof(eventType));
            else if (eventData is null)
                throw new ArgumentNullException(nameof(eventData));

            var request = CreateEventGridRequest(eventTopic, eventType, eventData);
            var response = _externalWebServiceRepository.PostAsync(request).Result;

            bool successful = response.IsSuccessStatusCode;
            if (_configurationService.VerboseLogging)
            {
                if (successful)
                {
                    _loggingService.LogMessage(LogCategory.Info, $"Pushed {eventType} Event Successfully", request, response);
                }
                else
                {
                    _loggingService.LogMessage(LogCategory.Error, $"Pushed {eventType} Event Unsuccessfully", request, response);
                }
            }

            return successful;
        }

        private ExternalWebServiceRequest CreateEventGridRequest(string eventTopic, string eventType, object eventData)
        {
            var eventGridEvent = new GenericEvent
            {
                Topic = eventTopic,
                Subject = "BusinessDivision/EMS",
                Id = Guid.NewGuid().ToString(),
                EventType = eventType,
                EventTime = DateTime.Now.ToString(),
                DataVersion = "1.0",
                Data = eventData
            };

            var eventGridEvents = new GenericEvent[] { eventGridEvent };

            return new ExternalWebServiceRequest
            {
                URL = _configurationService.EMSEventGridDomainUrl,
                Content = JsonConvert.SerializeObject(eventGridEvents),
                AuthorizationHeader = new KeyValuePair<string, string>(_configurationService.EMSEventGridDomainAuthKey, _configurationService.EMSEventGridDomainAuthToken)
            };
        }
    }
}

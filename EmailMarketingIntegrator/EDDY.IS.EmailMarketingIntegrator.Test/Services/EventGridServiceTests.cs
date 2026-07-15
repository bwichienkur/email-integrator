using Xunit;
using EDDY.IS.EmailMarketingIntegrator.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;
using Moq;
using EDDY.IS.EmailMarketingIntegrator.Data.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.Requests;
using Newtonsoft.Json;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.Responses;
using System.Net;
using EDDY.IS.EmailMarketingIntegrator.Test;
using System.Threading.Tasks;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services.Tests
{
    public class EventGridServiceTests
    {
        [Theory]
        [InlineData("topic", null)]
        [InlineData(null, "type")]
        public void PushEventTest_ArgumentNullExceptionForTopicAndType(string eventTopic, string eventType)
        {
            var eventData = new object();

            var service = GetEventGridService(out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository, out Mock<IConfigurationService> mockConfigurationService, out Mock<ILoggingService> mockLoggingService);

            Assert.Throws<ArgumentNullException>(() => service.PushEvent(eventTopic, eventType, eventData));
        }

        [Fact]
        public void PushEventTest_ArgumentNullExceptionForEventData()
        {
            string eventTopic = "topic";
            string eventType = "type";
            object eventData = null;

            var service = GetEventGridService(out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository, out Mock<IConfigurationService> mockConfigurationService, out Mock<ILoggingService> mockLoggingService);

            Assert.Throws<ArgumentNullException>(() => service.PushEvent(eventTopic, eventType, eventData));
        }

        [Theory]
        [InlineData(HttpStatusCode.OK, true)]
        [InlineData(HttpStatusCode.InternalServerError, false)]
        public void PushEventTest(HttpStatusCode statusCode, bool expectedResult)
        {
            string eventTopic = EventGridTopics.EmailMarketingIntegratorTopic;
            string eventGridEventType = EventGridEventTypes.InternalCorrespondentCreated;
            var eventData = new InternalCorrespondentCreatedEventData
            {
                CorrespondentId = 123
            };

            var eventGridEvent = new GenericEvent
            {
                Topic = eventTopic,
                Subject = "BusinessDivision/EMS",
                Id = Guid.NewGuid().ToString(),
                EventType = eventGridEventType,
                EventTime = DateTime.Now.ToString(),
                DataVersion = "1.0",
                Data = eventData
            };

            var eventGridEvents = new GenericEvent[] { eventGridEvent };

            string eventGridDomainUrl = "testurl";
            string eventGridAuthKey = "testAuthKey";
            string eventGridAuthToken = "testAuthToken";

            var request = new ExternalWebServiceRequest
            {
                URL = eventGridDomainUrl,
                Content = JsonConvert.SerializeObject(eventGridEvents),
                AuthorizationHeader = new KeyValuePair<string, string>(eventGridAuthKey, eventGridAuthToken)
            };

            var response = new ExternalWebServiceResponse
            {
                Content = string.Empty,
                StatusCode = (int)statusCode,
                IsSuccessStatusCode = expectedResult
            };

            var service = GetEventGridService(out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository, out Mock<IConfigurationService> mockConfigurationService, out Mock<ILoggingService> mockLoggingService);

            mockExternalWebServiceRepository.Setup(s => s.PostAsync(It.IsAny<ExternalWebServiceRequest>())).Returns(Task.FromResult(response));

            mockConfigurationService.Setup(s => s.EMSEventGridDomainUrl).Returns(eventGridDomainUrl);
            mockConfigurationService.Setup(s => s.EMSEventGridDomainAuthKey).Returns(eventGridAuthKey);
            mockConfigurationService.Setup(s => s.EMSEventGridDomainAuthToken).Returns(eventGridAuthToken);

            var successful = service.PushEvent(eventTopic, eventGridEventType, eventData);

            string logCategory = successful ? LogCategory.Info : LogCategory.Error;
            string status = successful ? "Successfully" : "Unsuccessfully";
            mockLoggingService.Verify(s => s.LogMessage(logCategory, $"Pushed {eventGridEventType} Event {status}", It.IsAny<ExternalWebServiceRequest>(), It.IsAny<ExternalWebServiceResponse>()), Times.Once);
            Assert.Equal(expectedResult, successful);
        }

        private EventGridService GetEventGridService(out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository, out Mock<IConfigurationService> mockConfigurationService, out Mock<ILoggingService> mockLoggingService)
        {
            mockExternalWebServiceRepository = new Mock<IExternalWebServiceRepository>();
            mockConfigurationService = new Mock<IConfigurationService>();
            mockLoggingService = new Mock<ILoggingService>();
            return new EventGridService(mockExternalWebServiceRepository.Object, mockConfigurationService.Object, mockLoggingService.Object);
        }
    }
}
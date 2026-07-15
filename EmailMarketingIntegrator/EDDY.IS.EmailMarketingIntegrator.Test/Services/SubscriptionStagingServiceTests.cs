using Xunit;
using EDDY.IS.EmailMarketingIntegrator.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using Moq;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using Newtonsoft.Json;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using EDDY.IS.EmailMarketingIntegrator.Test;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services.Tests
{
    public class SubscriptionStagingServiceTests
    {
        [Fact]
        public void StageSubscriptionsTest_ThrowsArgumentNullExceptionForNullEvent()
        {
            InternalCorrespondentCreatedEvent internalCorrespondentCreatedEvent = null;

            SubscriptionStagingService service = GetSubscriptionStagingService(out Mock<IExternalIntegrationListService> mockListService, out Mock<IInternalCorrespondentRetrievalService> mockCorrespondentRetrievalService, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService);

            var exception = Assert.Throws<ArgumentNullException>(() => service.StageSubscriptions(internalCorrespondentCreatedEvent));
            Assert.Equal($"Event or Event Data is null, Event: {JsonConvert.SerializeObject(internalCorrespondentCreatedEvent)} (Parameter 'internalCorrespondentCreatedEvent')", exception.Message);
        }

        [Fact]
        public void StageSubscriptionsTest_ThrowsArgumentNullExceptionForNullEventData()
        {
            var internalCorrespondentCreatedEvent = new InternalCorrespondentCreatedEvent
            {
                Data = null
            };

            SubscriptionStagingService service = GetSubscriptionStagingService(out Mock<IExternalIntegrationListService> mockListService, out Mock<IInternalCorrespondentRetrievalService> mockCorrespondentRetrievalService, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService);

            var exception = Assert.Throws<ArgumentNullException>(() => service.StageSubscriptions(internalCorrespondentCreatedEvent));
            Assert.Equal($"Event or Event Data is null, Event: {JsonConvert.SerializeObject(internalCorrespondentCreatedEvent)} (Parameter 'internalCorrespondentCreatedEvent')", exception.Message);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void StageSubscriptionsTest(bool eventServiceResponse)
        {
            var internalCorrespondentCreatedEvent = new InternalCorrespondentCreatedEvent
            {
                Data = new InternalCorrespondentCreatedEventData
                {
                    CorrespondentId = 123
                }
            };

            var correspondent = new Correspondent
            {
                CorrespondentId = internalCorrespondentCreatedEvent.Data.CorrespondentId,
                ExternalCorrespondentId = 456,
                ExternalIntegrationId = 100,
                LeadId = 789
            };

            var externalIntegrationLists = new List<ExternalIntegrationList>
            {
                new ExternalIntegrationList
                {
                    ExternalIntegrationId = 100,
                    ExternalListId = 1
                },
                new ExternalIntegrationList
                {
                    ExternalIntegrationId = 100,
                    ExternalListId = 2
                }
            };

            SubscriptionStagingService service = GetSubscriptionStagingService(out Mock<IExternalIntegrationListService> mockListService, out Mock<IInternalCorrespondentRetrievalService> mockCorrespondentRetrievalService, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService);

            mockCorrespondentRetrievalService.Setup(r => r.GetCorrespondent(correspondent.CorrespondentId)).Returns(correspondent);
            mockListService.Setup(s => s.GetExternalIntegrationLists(correspondent.ExternalIntegrationId)).Returns(externalIntegrationLists);
            mockEventGridService.Setup(s => s.PushEvent(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<object>())).Returns(eventServiceResponse);

            var successful = service.StageSubscriptions(internalCorrespondentCreatedEvent);

            Assert.Equal(eventServiceResponse, successful);
        }

        private SubscriptionStagingService GetSubscriptionStagingService(out Mock<IExternalIntegrationListService> mockListService, out Mock<IInternalCorrespondentRetrievalService> mockCorrespondentRetrievalService, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService)
        {
            mockListService = new Mock<IExternalIntegrationListService>();
            mockCorrespondentRetrievalService = new Mock<IInternalCorrespondentRetrievalService>();
            mockLoggingService = new Mock<ILoggingService>();
            mockEventGridService = new Mock<IEventGridService>();
            return new SubscriptionStagingService(mockListService.Object, mockCorrespondentRetrievalService.Object, mockLoggingService.Object, mockEventGridService.Object);
        }
    }
}
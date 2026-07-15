using Xunit;
using EDDY.IS.EmailMarketingIntegrator.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using Moq;
using Newtonsoft.Json;
using EDDY.IS.EmailMarketingIntegrator.Core.Exceptions;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using EDDY.IS.EmailMarketingIntegrator.Test;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services.Tests
{
    public class SubscriptionServiceTests
    {
        [Fact]
        public void SubscribeToListTest_ThrowsArgumentNullExceptionForNullEvent()
        {
            ListSubscriptionStagedEvent listSubscriptionStagedEvent = null;

            SubscriptionService service = GetSubscriptionService(out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<IInternalCorrespondentRetrievalService> mockCorrespondentRetrievalService, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService);

            var exception = Assert.Throws<ArgumentNullException>(() => service.SubscribeToList(listSubscriptionStagedEvent));
            Assert.Equal($"Event or Event Data is null, Event: {JsonConvert.SerializeObject(listSubscriptionStagedEvent)} (Parameter 'listSubscriptionStagedEvent')", exception.Message);
        }

        [Fact]
        public void SubscribeToListTest_ThrowsArgumentNullExceptionForNullEventData()
        {
            var listSubscriptionStagedEvent = new ListSubscriptionStagedEvent
            {
                Data = null
            };

            SubscriptionService service = GetSubscriptionService(out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<IInternalCorrespondentRetrievalService> mockCorrespondentRetrievalService, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService);

            var exception = Assert.Throws<ArgumentNullException>(() => service.SubscribeToList(listSubscriptionStagedEvent));
            Assert.Equal($"Event or Event Data is null, Event: {JsonConvert.SerializeObject(listSubscriptionStagedEvent)} (Parameter 'listSubscriptionStagedEvent')", exception.Message);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void SubscribeToListTest_Successful(bool addContactToListResponse)
        {
            ListSubscriptionStagedEvent listSubscriptionStagedEvent = GetTestListSubscriptionStagedEvent();

            var correspondent = new Correspondent
            {
                CorrespondentId = listSubscriptionStagedEvent.Data.CorrespondentId,
                ExternalCorrespondentId = 456,
                ExternalIntegrationId = 100,
                LeadId = 789
            };

            SubscriptionService service = GetSubscriptionService(out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<IInternalCorrespondentRetrievalService> mockCorrespondentRetrievalService, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService);

            mockCorrespondentRetrievalService.Setup(r => r.GetCorrespondent(correspondent.CorrespondentId)).Returns(correspondent);
            mockActiveCampaignService.Setup(s => s.AddContactToList(correspondent.ExternalIntegrationId, correspondent.ExternalCorrespondentId, listSubscriptionStagedEvent.Data.ListId)).Returns(addContactToListResponse);

            var successful = service.SubscribeToList(listSubscriptionStagedEvent);

            Assert.Equal(addContactToListResponse, successful);
        }

        private ListSubscriptionStagedEvent GetTestListSubscriptionStagedEvent()
        {
            return new ListSubscriptionStagedEvent
            {
                Data = new ListSubscriptionStagedEventData
                {
                    CorrespondentId = 123,
                    ListId = 1
                }
            };
        }

        private SubscriptionService GetSubscriptionService(out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<IInternalCorrespondentRetrievalService> mockCorrespondentRetrievalService, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService)
        {
            mockActiveCampaignService = new Mock<IActiveCampaignService>();
            mockCorrespondentRetrievalService = new Mock<IInternalCorrespondentRetrievalService>();
            mockLoggingService = new Mock<ILoggingService>();
            mockEventGridService = new Mock<IEventGridService>();
            return new SubscriptionService(mockActiveCampaignService.Object, mockCorrespondentRetrievalService.Object, mockLoggingService.Object, mockEventGridService.Object, null, null);
        }
    }
}
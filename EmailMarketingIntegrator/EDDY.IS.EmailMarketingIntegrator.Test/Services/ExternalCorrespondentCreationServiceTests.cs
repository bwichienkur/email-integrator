using Xunit;
using EDDY.IS.EmailMarketingIntegrator.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using Moq;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using EDDY.IS.EmailMarketingIntegrator.Core.Exceptions;
using EDDY.IS.EmailMarketingIntegrator.Test;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using Newtonsoft.Json;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services.Tests
{
    public class ExternalCorrespondentCreationServiceTests
    {
        [Fact]
        public void CreateExternalCorrespondentTest_ThrowsArgumentNullExceptionForNullEvent()
        {
            LeadDeliveredEvent leadDeliveredEvent = null;

            ExternalCorrespondentCreationService service = GetExternalCorrespondentCreationService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService);

            var exception = Assert.Throws<ArgumentNullException>(() => service.CreateExternalCorrespondent(leadDeliveredEvent));
            Assert.Equal($"Event or Event Data is null, Event: {JsonConvert.SerializeObject(leadDeliveredEvent)} (Parameter 'leadDeliveredEvent')", exception.Message);
        }

        [Fact]
        public void CreateExternalCorrespondentTest_ThrowsArgumentNullExceptionForNullEventData()
        {
            var leadDeliveredEvent = new LeadDeliveredEvent
            {
                Data = null
            };

            ExternalCorrespondentCreationService service = GetExternalCorrespondentCreationService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService);

            var exception = Assert.Throws<ArgumentNullException>(() => service.CreateExternalCorrespondent(leadDeliveredEvent));
            Assert.Equal($"Event or Event Data is null, Event: {JsonConvert.SerializeObject(leadDeliveredEvent)} (Parameter 'leadDeliveredEvent')", exception.Message);
        }

        [Fact]
        public void CreateExternalCorrespondentTest_SkipWhenExternalIntegrationNotFound()
        {
            Lead lead = TestHelper.GetTestLead();
            LeadDeliveredEvent leadDeliveredEvent = GetLeadDeliveredEvent(lead);

            IExternalIntegration externalIntegration = null;

            ExternalCorrespondentCreationService service = GetExternalCorrespondentCreationService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService);

            mockLeadService.Setup(s => s.GetLeadByISLeadId(leadDeliveredEvent.Data.ISLeadId)).Returns(lead);
            mockExternalIntegrationService.Setup(s => s.GetExternalIntegrationByInstitutionId(lead.InstitutionId)).Returns(externalIntegration);

            bool successful = service.CreateExternalCorrespondent(leadDeliveredEvent);
            bool sub = false;
            mockActiveCampaignService.Verify(s => s.CreateContact(It.IsAny<Lead>(), out sub), Times.Never);
            mockEventGridService.Verify(s => s.PushEvent(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<object>()), Times.Never);

            Assert.False(successful);
        }


        [Theory]
        [InlineData(123, true)]
        [InlineData(0, false)]
        public void CreateExternalCorrespondentTest(int contactIdResponse, bool expectedResult)
        {
            Lead lead = TestHelper.GetTestLead();
            LeadDeliveredEvent leadDeliveredEvent = GetLeadDeliveredEvent(lead);

            int externalIntegrationId = 567;
            var mockExternalIntegration = new Mock<IExternalIntegration>();
            mockExternalIntegration.Setup(i => i.ExternalIntegrationId).Returns(externalIntegrationId);

            ExternalCorrespondentCreationService service = GetExternalCorrespondentCreationService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService);
            bool sub = false;
            mockLeadService.Setup(s => s.GetLeadByISLeadId(leadDeliveredEvent.Data.ISLeadId)).Returns(lead);
            mockExternalIntegrationService.Setup(s => s.GetExternalIntegrationByInstitutionId(lead.InstitutionId)).Returns(mockExternalIntegration.Object);
            mockActiveCampaignService.Setup(s => s.CreateContact(It.Is<Lead>(l => TestHelper.Compare(l, lead)), out sub)).Returns(contactIdResponse);

            bool successful = service.CreateExternalCorrespondent(leadDeliveredEvent);


            if (expectedResult)
            {
                var eventData = new ExternalCorrespondentCreatedEventData 
                { 
                    ExternalCorrespondentId = contactIdResponse,
                    LeadId = lead.LeadId,
                    ExternalIntegrationId = externalIntegrationId
                };

                mockEventGridService.Verify(s => s.PushEvent(It.Is<string>(v => v.Equals(EventGridTopics.EmailMarketingIntegratorTopic)), It.Is<string>(v => v.Equals(EventGridEventTypes.ExternalCorrespondentCreated)), It.Is<ExternalCorrespondentCreatedEventData>(e => TestHelper.Compare(e, eventData))));
            }

            Assert.Equal(expectedResult, successful);
        }

        private LeadDeliveredEvent GetLeadDeliveredEvent(Lead lead)
        {
            return new LeadDeliveredEvent
            {
                Data = new LeadDeliveredEventData
                {
                    ISLeadId = lead.ISLeadId
                }
            };
        }

        private ExternalCorrespondentCreationService GetExternalCorrespondentCreationService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService)
        {
            mockLeadService = new Mock<ILeadService>();
            mockExternalIntegrationService = new Mock<IExternalIntegrationService>();
            mockActiveCampaignService = new Mock<IActiveCampaignService>();
            mockLoggingService = new Mock<ILoggingService>();
            mockEventGridService = new Mock<IEventGridService>();
            return new ExternalCorrespondentCreationService(mockLeadService.Object, mockExternalIntegrationService.Object, mockActiveCampaignService.Object, mockLoggingService.Object, mockEventGridService.Object);
        }
    }
}
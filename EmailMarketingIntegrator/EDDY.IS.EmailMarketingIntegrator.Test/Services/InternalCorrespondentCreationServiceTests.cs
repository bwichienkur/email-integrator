using Xunit;
using EDDY.IS.EmailMarketingIntegrator.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using Moq;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using Newtonsoft.Json;
using EDDY.IS.EmailMarketingIntegrator.Test;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services.Tests
{
    public class InternalCorrespondentCreationServiceTests
    {
        [Fact]
        public void CreateInternalCorrespondentTest_ThrowsArgumentNullExceptionForNullEvent()
        {
            ExternalCorrespondentCreatedEvent externalCorrespondentCreatedEvent = null;

            InternalCorrespondentCreationService service = GetInternalCorrespondentCreationService(out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService);

            var exception = Assert.Throws<ArgumentNullException>(() => service.CreateInternalCorrespondent(externalCorrespondentCreatedEvent));
            Assert.Equal($"Event or Event Data is null, Event: {JsonConvert.SerializeObject(externalCorrespondentCreatedEvent)} (Parameter 'externalCorrespondentCreatedEvent')", exception.Message);
        }

        [Fact]
        public void CreateInternalCorrespondentTest_ThrowsArgumentNullExceptionForNullEventData()
        {
            var externalCorrespondentCreatedEvent = new ExternalCorrespondentCreatedEvent
            {
                Data = null
            };

            InternalCorrespondentCreationService service = GetInternalCorrespondentCreationService(out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService);

            var exception = Assert.Throws<ArgumentNullException>(() => service.CreateInternalCorrespondent(externalCorrespondentCreatedEvent));
            Assert.Equal($"Event or Event Data is null, Event: {JsonConvert.SerializeObject(externalCorrespondentCreatedEvent)} (Parameter 'externalCorrespondentCreatedEvent')", exception.Message);
        }

        [Theory]
        [InlineData(123, true)]
        [InlineData(0, false)]
        public void CreateExternalCorrespondentTest(int correspondentIdResponse, bool expectedResult)
        {
            ExternalCorrespondentCreatedEvent externalCorrespondentCreatedEvent = GetExternalCorrespondentCreatedEvent();

            InternalCorrespondentCreationService service = GetInternalCorrespondentCreationService(out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService);

            var correspondent = new Correspondent
            {
                LeadId = externalCorrespondentCreatedEvent.Data.LeadId,
                ExternalCorrespondentId = externalCorrespondentCreatedEvent.Data.ExternalCorrespondentId,
                ExternalIntegrationId = externalCorrespondentCreatedEvent.Data.ExternalIntegrationId
            };

            mockCorrespondentRepository.Setup(s => s.CreateCorrespondent(It.Is<Correspondent>(c => TestHelper.Compare(c, correspondent)))).Returns(correspondentIdResponse);

            bool successful = service.CreateInternalCorrespondent(externalCorrespondentCreatedEvent);

            if (expectedResult)
            {
                var eventData = new InternalCorrespondentCreatedEventData
                {
                    CorrespondentId = correspondentIdResponse
                };

                mockEventGridService.Verify(s => s.PushEvent(It.Is<string>(v => v.Equals(EventGridTopics.EmailMarketingIntegratorTopic)), It.Is<string>(v => v.Equals(EventGridEventTypes.InternalCorrespondentCreated)), It.Is<InternalCorrespondentCreatedEventData>(e => TestHelper.Compare(e, eventData))));
            }

            string logCategory = successful ? LogCategory.Info : LogCategory.Error;
            string status = successful ? "Successful" : "Unsuccessful";
            string message = $"CreateInternalCorrespondent: {status}, CorrespondentId: {correspondentIdResponse}, LeadId: {externalCorrespondentCreatedEvent.Data.LeadId}";

            mockLoggingService.Verify(s => s.LogMessage(logCategory, message), Times.Once);
            Assert.Equal(expectedResult, successful);
        }

        private ExternalCorrespondentCreatedEvent GetExternalCorrespondentCreatedEvent()
        {
            return new ExternalCorrespondentCreatedEvent
            {
                Data = new ExternalCorrespondentCreatedEventData
                {
                    LeadId = 1234,
                    ExternalCorrespondentId = 567,
                    ExternalIntegrationId = 1
                }
            };
        }

        private InternalCorrespondentCreationService GetInternalCorrespondentCreationService(out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService)
        {
            mockCorrespondentRepository = new Mock<ICorrespondentRepository>();
            mockLoggingService = new Mock<ILoggingService>();
            mockEventGridService = new Mock<IEventGridService>();
            return new InternalCorrespondentCreationService(mockCorrespondentRepository.Object, mockLoggingService.Object, mockEventGridService.Object);
        }
    }
}
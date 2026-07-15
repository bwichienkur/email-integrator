using Xunit;
using EDDY.IS.EmailMarketingIntegrator.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using Moq;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using Newtonsoft.Json;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using EDDY.IS.EmailMarketingIntegrator.Test;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services.Tests
{
    public class CustomFieldValueStagingServiceTests
    {
        [Fact]
        public void StageCustomFieldValuesTest_ThrowsArgumentNullExceptionForNullEvent()
        {
            InternalCorrespondentCreatedEvent correspondentCreatedEvent = null;
            
            CustomFieldValueStagingService service = GetCustomFieldValueStagingService(out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<IInternalCorrespondentRetrievalService> mockCorrespondentRetrievalService, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService);

            var exception = Assert.Throws<ArgumentNullException>(() => service.StageCustomFieldValues(correspondentCreatedEvent));
            Assert.Equal($"Event or Event Data is null, Event: {JsonConvert.SerializeObject(correspondentCreatedEvent)} (Parameter 'correspondentCreatedEvent')", exception.Message);
        }

        [Fact]
        public void StageCustomFieldValuesTest_ThrowsArgumentNullExceptionForNullEventData()
        {
            var correspondentCreatedEvent = new InternalCorrespondentCreatedEvent
            {
                Data = null
            };

            CustomFieldValueStagingService service = GetCustomFieldValueStagingService(out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<IInternalCorrespondentRetrievalService> mockCorrespondentRetrievalService, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService);

            var exception = Assert.Throws<ArgumentNullException>(() => service.StageCustomFieldValues(correspondentCreatedEvent));
            Assert.Equal($"Event or Event Data is null, Event: {JsonConvert.SerializeObject(correspondentCreatedEvent)} (Parameter 'correspondentCreatedEvent')", exception.Message);
        }

        [Fact]
        public void StageCustomFieldValuesTest()
        {
            var correspondentCreatedEvent = new InternalCorrespondentCreatedEvent
            {
                Data = new InternalCorrespondentCreatedEventData
                {
                    CorrespondentId = 123
                }
            };

            var correspondent = new Correspondent
            {
                CorrespondentId = correspondentCreatedEvent.Data.CorrespondentId,
                ExternalCorrespondentId = 456,
                ExternalIntegrationId = 100,
                LeadId = 789
            };

            string contactId = correspondent.ExternalCorrespondentId.ToString();

            var activeCampaignCustomFieldValues = new ActiveCampaignCustomFieldValue[]
            {
                new ActiveCampaignCustomFieldValue { Contact = contactId, Field = "1", Value = "TestLeadId" },
                new ActiveCampaignCustomFieldValue { Contact = contactId, Field = "2", Value = "TestOrganization" },
                new ActiveCampaignCustomFieldValue { Contact = contactId, Field = "3", Value = "TestLocationId" },
                new ActiveCampaignCustomFieldValue { Contact = contactId, Field = "4", Value = "TestLocation" },
                new ActiveCampaignCustomFieldValue { Contact = contactId, Field = "5", Value = "TestLeadState" },
                new ActiveCampaignCustomFieldValue { Contact = contactId, Field = "6", Value = "TestLeadStatus" },
                new ActiveCampaignCustomFieldValue { Contact = contactId, Field = "7", Value = "TestDayPhone" },
                new ActiveCampaignCustomFieldValue { Contact = contactId, Field = "8", Value = "TestAddress1" },
                new ActiveCampaignCustomFieldValue { Contact = contactId, Field = "9", Value = "City" },
                new ActiveCampaignCustomFieldValue { Contact = contactId, Field = "10", Value = "TestState" },
                new ActiveCampaignCustomFieldValue { Contact = contactId, Field = "11", Value = "TestZipCode" },
                new ActiveCampaignCustomFieldValue { Contact = contactId, Field = "12", Value = "TestCountry" },
                new ActiveCampaignCustomFieldValue { Contact = contactId, Field = "13", Value = "TestProgram" },
                new ActiveCampaignCustomFieldValue { Contact = contactId, Field = "14", Value = "TestGradYear" },
                new ActiveCampaignCustomFieldValue { Contact = contactId, Field = "15", Value = "TestIsTest" },
                new ActiveCampaignCustomFieldValue { Contact = contactId, Field = "16", Value = "TestDateCreated" },
            };

            CustomFieldValueStagingService service = GetCustomFieldValueStagingService(out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<IInternalCorrespondentRetrievalService> mockCorrespondentRetrievalService, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService);
            mockCorrespondentRetrievalService.Setup(r => r.GetCorrespondent(correspondent.CorrespondentId)).Returns(correspondent);
            mockActiveCampaignService.Setup(s => s.GetCustomFieldValues(correspondent)).Returns(activeCampaignCustomFieldValues);

            foreach (var customFieldValue in activeCampaignCustomFieldValues)
            {
                var eventData = new CustomFieldValueStagedEventData 
                { 
                    ExternalCorrespondentId = correspondent.ExternalCorrespondentId, 
                    ExternalIntegrationId = correspondent.ExternalIntegrationId, 
                    FieldId = customFieldValue.Field, 
                    Value = customFieldValue.Value
                };

                mockEventGridService.Setup(s => s.PushEvent(EventGridTopics.EmailMarketingIntegratorTopic, EventGridEventTypes.CustomFieldValueStaged, It.Is<CustomFieldValueStagedEventData>(e => TestHelper.Compare(e, eventData)))).Returns(true);
            }

            var result = service.StageCustomFieldValues(correspondentCreatedEvent);

            Assert.True(result);
        }

        private CustomFieldValueStagingService GetCustomFieldValueStagingService(out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<IInternalCorrespondentRetrievalService> mockCorrespondentRetrievalService, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService)
        {
            mockActiveCampaignService = new Mock<IActiveCampaignService>();
            mockCorrespondentRetrievalService = new Mock<IInternalCorrespondentRetrievalService>();
            mockLoggingService = new Mock<ILoggingService>();
            mockEventGridService = new Mock<IEventGridService>();
            return new CustomFieldValueStagingService(mockActiveCampaignService.Object, mockCorrespondentRetrievalService.Object, mockLoggingService.Object, mockEventGridService.Object);
        }
    }
}
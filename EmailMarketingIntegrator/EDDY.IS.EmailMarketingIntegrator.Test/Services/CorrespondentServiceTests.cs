using Xunit;
using EDDY.IS.EmailMarketingIntegrator.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO;
using Moq;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using EDDY.IS.EmailMarketingIntegrator.Core.Exceptions;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using FluentAssertions;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.Responses;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Entities;
using Newtonsoft.Json;
using EDDY.IS.EmailMarketingIntegrator.Test;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services.Tests
{
    public class CorrespondentServiceTests
    {
        [Fact]
        public void CreateCorrespondentTest_ThrowsArgumentNullException()
        {
            ISLeadEvent createEvent = null;

            CorrespondentService service = GetCorrespondentService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService, out Mock<IExternalIntegrationListService> mockListService, out Mock<IEventGridService> mockEventGridService);

            Assert.Throws<ArgumentNullException>(() => service.CreateCorrespondent(createEvent));
        }

        [Fact]
        public void CreateCorrespondentTest_ThrowsEventDataMissingException()
        {
            ISLeadEvent createEvent = new ISLeadEvent
            {
                Data = null
            };

            CorrespondentService service = GetCorrespondentService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService, out Mock<IExternalIntegrationListService> mockListService, out Mock<IEventGridService> mockEventGridService);

            Assert.Throws<EventDataMissingException>(() => service.CreateCorrespondent(createEvent));
        }

        [Fact]
        public void CreateCorrespondentTest_SkipWhenExternalIntegrationNotFound()
        {
            Lead lead = TestHelper.GetTestLead();

            var isLeadEvent = new ISLeadEvent
            {
                Data = new ISLeadEventData
                {
                    ISLeadId = lead.ISLeadId
                }
            };

            IExternalIntegration externalIntegration = null;

            CorrespondentService service = GetCorrespondentService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService, out Mock<IExternalIntegrationListService> mockListService, out Mock<IEventGridService> mockEventGridService);

            mockLeadService.Setup(s => s.GetLeadByISLeadId(isLeadEvent.Data.ISLeadId)).Returns(lead);
            mockExternalIntegrationService.Setup(s => s.GetExternalIntegrationByInstitutionId(lead.InstitutionId)).Returns(externalIntegration);

            bool successful = service.CreateCorrespondent(isLeadEvent);
            bool output = false;
            mockActiveCampaignService.Verify(s => s.CreateContact(It.IsAny<Lead>(), out output), Times.Never);
            mockCorrespondentRepository.Verify(r => r.CreateCorrespondent(It.IsAny<Correspondent>()), Times.Never);
            Assert.False(successful);
        }


        [Theory]
        [InlineData(123, true)]
        [InlineData(0, false)]
        public void CreateCorrespondentTest(int contactIdResponse, bool expectedResult)
        {
            Lead lead = TestHelper.GetTestLead();

            var isLeadEvent = new ISLeadEvent
            {
                Data = new ISLeadEventData
                {
                    ISLeadId = lead.ISLeadId
                }
            };

            int externalIntegrationId = 567;
            var mockExternalIntegration = new Mock<IExternalIntegration>();
            mockExternalIntegration.Setup(i => i.ExternalIntegrationId).Returns(externalIntegrationId);

            var correspondent = new Correspondent
            {
                LeadId = lead.LeadId,
                ExternalCorrespondentId = contactIdResponse,
                ExternalIntegrationId = externalIntegrationId
            };

            int correspondentId = 987;

            CorrespondentService service = GetCorrespondentService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService, out Mock<IExternalIntegrationListService> mockListService, out Mock<IEventGridService> mockEventGridService);

            bool output = false;
            mockLeadService.Setup(s => s.GetLeadByISLeadId(isLeadEvent.Data.ISLeadId)).Returns(lead);
            mockExternalIntegrationService.Setup(s => s.GetExternalIntegrationByInstitutionId(lead.InstitutionId)).Returns(mockExternalIntegration.Object);
            mockActiveCampaignService.Setup(s => s.CreateContact(It.Is<Lead>(l => TestHelper.Compare(l, lead)), out output)).Returns(contactIdResponse);

            mockCorrespondentRepository.Setup(s => s.CreateCorrespondent(It.Is<Correspondent>(c => TestHelper.Compare(c, correspondent)))).Returns(correspondentId);


            bool successful = service.CreateCorrespondent(isLeadEvent);

            Assert.Equal(expectedResult, successful);
        }

        [Theory]
        [InlineData(6547)]
        [InlineData(0)]
        public void CreateCorrespondentTest_Logging(int correspondentId)
        {
            Lead lead = TestHelper.GetTestLead();

            var isLeadEvent = new ISLeadEvent
            {
                Data = new ISLeadEventData
                {
                    ISLeadId = lead.ISLeadId
                }
            };

            int externalIntegrationId = 567;
            var mockExternalIntegration = new Mock<IExternalIntegration>();
            mockExternalIntegration.Setup(i => i.ExternalIntegrationId).Returns(externalIntegrationId);

            int contactIdResponse = 234;

            var correspondent = new Correspondent
            {
                LeadId = lead.LeadId,
                ExternalCorrespondentId = contactIdResponse,
                ExternalIntegrationId = externalIntegrationId,
                CorrespondentId = correspondentId
            };

            CorrespondentService service = GetCorrespondentService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService, out Mock<IExternalIntegrationListService> mockListService, out Mock<IEventGridService> mockEventGridService);

            bool output = false;
            mockLeadService.Setup(s => s.GetLeadByISLeadId(isLeadEvent.Data.ISLeadId)).Returns(lead);
            mockExternalIntegrationService.Setup(s => s.GetExternalIntegrationByInstitutionId(lead.InstitutionId)).Returns(mockExternalIntegration.Object);
            mockActiveCampaignService.Setup(s => s.CreateContact(lead, out output)).Returns(contactIdResponse);
            mockCorrespondentRepository.Setup(s => s.CreateCorrespondent(It.Is<Correspondent>(c => TestHelper.Compare(c, correspondent)))).Returns(correspondentId);

            bool successful = service.CreateCorrespondent(isLeadEvent);

            string logCategory = successful ? LogCategory.Info : LogCategory.Error;
            string status = successful ? "Successful" : "Unsuccessful";
            string message = $"{status} CreateCorrespondent, ContactId: {contactIdResponse}, LeadId: {lead.LeadId}";

            mockLoggingService.Verify(s => s.LogMessage(logCategory, message), Times.Once);
        }

        [Fact]
        public void AddCorrespondentToListTest_ThrowsArgumentNullException()
        {
            ListSubscriptionStagedEvent listSubscriptionStagedEvent = null;

            CorrespondentService service = GetCorrespondentService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService, out Mock<IExternalIntegrationListService> mockListService, out Mock<IEventGridService> mockEventGridService);

            Assert.Throws<ArgumentNullException>(() => service.AddCorrespondentToList(listSubscriptionStagedEvent));
        }

        [Fact]
        public void AddCorrespondentToListTest_ThrowsEventDataMissingException()
        {
            var listSubscriptionStagedEvent = new ListSubscriptionStagedEvent
            {
                Data = null
            };

            CorrespondentService service = GetCorrespondentService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService, out Mock<IExternalIntegrationListService> mockListService, out Mock<IEventGridService> mockEventGridService);

            Assert.Throws<EventDataMissingException>(() => service.AddCorrespondentToList(listSubscriptionStagedEvent));
        }

        [Fact]
        public void AddCorrespondentToListTest_ThrowsCorrespondentNotFoundException()
        {
            ListSubscriptionStagedEvent listSubscriptionStagedEvent = GetTestListSubscriptionStagedEvent();

            Correspondent correspondent = null;

            CorrespondentService service = GetCorrespondentService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService, out Mock<IExternalIntegrationListService> mockListService, out Mock<IEventGridService> mockEventGridService);

            mockCorrespondentRepository.Setup(r => r.GetCorrespondent(listSubscriptionStagedEvent.Data.CorrespondentId)).Returns(correspondent);

            var exception = Assert.Throws<CorrespondentNotFoundException>(() => service.AddCorrespondentToList(listSubscriptionStagedEvent));
            Assert.Equal($"Correspondent Not Found, CorrespondentId: {listSubscriptionStagedEvent.Data.CorrespondentId}", exception.Message);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void AddCorrespondentToListTest_Successful(bool addContactToListResponse)
        {
            ListSubscriptionStagedEvent listSubscriptionStagedEvent = GetTestListSubscriptionStagedEvent();

            var correspondent = new Correspondent
            {
                CorrespondentId = listSubscriptionStagedEvent.Data.CorrespondentId,
                ExternalCorrespondentId = 456,
                ExternalIntegrationId = 100,
                LeadId = 789
            };

            CorrespondentService service = GetCorrespondentService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService, out Mock<IExternalIntegrationListService> mockListService, out Mock<IEventGridService> mockEventGridService);

            mockCorrespondentRepository.Setup(r => r.GetCorrespondent(correspondent.CorrespondentId)).Returns(correspondent);
            mockActiveCampaignService.Setup(s => s.AddContactToList(correspondent.ExternalIntegrationId, correspondent.ExternalCorrespondentId, listSubscriptionStagedEvent.Data.ListId)).Returns(addContactToListResponse);

            var successful = service.AddCorrespondentToList(listSubscriptionStagedEvent);

            string logCategory = successful ? LogCategory.Info : LogCategory.Error;
            string status = successful ? "Successful" : "Unsuccessful";
            string message = $"{status} AddCorrespondentToList, ExternalCorrespondentId: {correspondent.ExternalCorrespondentId}, ListId: {listSubscriptionStagedEvent.Data.ListId}";

            mockLoggingService.Verify(s => s.LogMessage(logCategory, message), Times.Once);
            Assert.Equal(addContactToListResponse, successful);
        }

        [Fact]
        public void StageCorrespondentSubscription_ThrowsArgumentNullException()
        {
            CorrespondentEvent correspondentEvent = null;

            CorrespondentService service = GetCorrespondentService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService, out Mock<IExternalIntegrationListService> mockListService, out Mock<IEventGridService> mockEventGridService);

            Assert.Throws<ArgumentNullException>(() => service.StageCorrespondentSubscriptions(correspondentEvent));
        }

        [Fact]
        public void StageCorrespondentSubscription_ThrowsEventDataMissingException()
        {
            var correspondentEvent = new CorrespondentEvent
            {
                Data = null
            };

            CorrespondentService service = GetCorrespondentService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService, out Mock<IExternalIntegrationListService> mockListService, out Mock<IEventGridService> mockEventGridService);

            Assert.Throws<EventDataMissingException>(() => service.StageCorrespondentSubscriptions(correspondentEvent));
        }

        [Fact]
        public void StageCorrespondentSubscription_Successful()
        {
            var correspondentEvent = new CorrespondentEvent
            {
                Data = new CorrespondentEventData
                {
                    CorrespondentId = 123
                }
            };

            var correspondent = new Correspondent
            {
                CorrespondentId = correspondentEvent.Data.CorrespondentId,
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

            CorrespondentService service = GetCorrespondentService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService, out Mock<IExternalIntegrationListService> mockListService, out Mock<IEventGridService> mockEventGridService);

            mockCorrespondentRepository.Setup(r => r.GetCorrespondent(correspondent.CorrespondentId)).Returns(correspondent);
            mockListService.Setup(s => s.GetExternalIntegrationLists(correspondent.ExternalIntegrationId)).Returns(externalIntegrationLists);

            mockEventGridService.Setup(s => s.PushEvent(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<object>())).Returns(true);

            var successful = service.StageCorrespondentSubscriptions(correspondentEvent);

            Assert.True(successful);
        }

        [Fact]
        public void StageCorrespondentCustomFieldValuesTest_ThrowsArgumentNullException()
        {
            SubscribedToListEvent subscribedToListEvent = null;

            CorrespondentService service = GetCorrespondentService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService, out Mock<IExternalIntegrationListService> mockListService, out Mock<IEventGridService> mockEventGridService);

            Assert.Throws<ArgumentNullException>(() => service.StageCorrespondentCustomFieldValues(subscribedToListEvent));
        }

        [Fact]
        public void StageCorrespondentCustomFieldValuesTest_ThrowsEventDataMissingException()
        {
            var subscribedToListEvent = new SubscribedToListEvent
            {
                Data = null
            };

            CorrespondentService service = GetCorrespondentService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService, out Mock<IExternalIntegrationListService> mockListService, out Mock<IEventGridService> mockEventGridService);

            Assert.Throws<EventDataMissingException>(() => service.StageCorrespondentCustomFieldValues(subscribedToListEvent));
        }

        [Fact]
        public void StageCorrespondentCustomFieldValuesTest()
        {
            var subscribedToListEvent = new SubscribedToListEvent
            {
                Data = new SubscribedToListEventData
                {
                    CorrespondentId = 123
                }
            };

            var correspondent = new Correspondent
            {
                CorrespondentId = subscribedToListEvent.Data.CorrespondentId,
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

            CorrespondentService service = GetCorrespondentService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService, out Mock<IExternalIntegrationListService> mockListService, out Mock<IEventGridService> mockEventGridService);
            mockCorrespondentRepository.Setup(r => r.GetCorrespondent(correspondent.CorrespondentId)).Returns(correspondent);
            mockActiveCampaignService.Setup(s => s.GetCustomFieldValues(correspondent)).Returns(activeCampaignCustomFieldValues);

            mockEventGridService.Setup(s => s.PushEvent(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<object>())).Returns(true);

            var result = service.StageCorrespondentCustomFieldValues(subscribedToListEvent);

            Assert.True(result);
        }

        [Fact]
        public void SetCorrespondentCustomFieldValueTest_ThrowsArgumentNullException()
        {
            CustomFieldValueStagedEvent setCustomFieldValueEvent = null;

            CorrespondentService service = GetCorrespondentService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService, out Mock<IExternalIntegrationListService> mockListService, out Mock<IEventGridService> mockEventGridService);

            Assert.Throws<ArgumentNullException>(() => service.SetCorrespondentCustomFieldValue(setCustomFieldValueEvent));
        }

        [Fact]
        public void SetCorrespondentCustomFieldValueTest_ThrowsEventDataMissingException()
        {
            CustomFieldValueStagedEvent setCustomFieldValueEvent = new CustomFieldValueStagedEvent
            {
                Data = null
            };

            CorrespondentService service = GetCorrespondentService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService, out Mock<IExternalIntegrationListService> mockListService, out Mock<IEventGridService> mockEventGridService);

            Assert.Throws<EventDataMissingException>(() => service.SetCorrespondentCustomFieldValue(setCustomFieldValueEvent));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void SetCorrespondentCustomFieldValueTest_Successful(bool setCustomFieldValue)
        {
            var customFieldValueStagedEvent = new CustomFieldValueStagedEvent
            {
                Data = new CustomFieldValueStagedEventData
                {
                    ExternalIntegrationId = 1,
                    ExternalCorrespondentId = 2,
                    FieldId = "3",
                    Value = "TestValue"
                }
            };

            var customFieldValue = new ActiveCampaignCustomFieldValue
            {
                Contact = customFieldValueStagedEvent.Data.ExternalCorrespondentId.ToString(),
                Field = customFieldValueStagedEvent.Data.FieldId,
                Value = customFieldValueStagedEvent.Data.Value
            };

            CorrespondentService service = GetCorrespondentService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService, out Mock<IExternalIntegrationListService> mockListService, out Mock<IEventGridService> mockEventGridService);

            mockActiveCampaignService.Setup(s => s.SetCustomFieldValue(customFieldValueStagedEvent.Data.ExternalIntegrationId, It.Is<ActiveCampaignCustomFieldValue>(v => TestHelper.Compare(v, customFieldValue)))).Returns(setCustomFieldValue);

            var successful = service.SetCorrespondentCustomFieldValue(customFieldValueStagedEvent);

            Assert.Equal(setCustomFieldValue, successful);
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

        private CorrespondentService GetCorrespondentService(out Mock<ILeadService> mockLeadService, out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService, out Mock<IExternalIntegrationListService> mockListService, out Mock<IEventGridService> mockEventGridService)
        {
            mockLeadService = new Mock<ILeadService>();
            mockExternalIntegrationService = new Mock<IExternalIntegrationService>();
            mockActiveCampaignService = new Mock<IActiveCampaignService>();
            mockCorrespondentRepository = new Mock<ICorrespondentRepository>();
            mockLoggingService = new Mock<ILoggingService>();
            mockListService = new Mock<IExternalIntegrationListService>();
            mockEventGridService = new Mock<IEventGridService>();
            return new CorrespondentService(mockLeadService.Object, mockExternalIntegrationService.Object, mockActiveCampaignService.Object, mockCorrespondentRepository.Object, mockLoggingService.Object, mockListService.Object, mockEventGridService.Object);
        }
    }
}
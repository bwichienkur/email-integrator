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
using EDDY.IS.EmailMarketingIntegrator.Test;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services.Tests
{
    public class CustomFieldValueCreationServiceTests
    {
        [Fact]
        public void SetCustomFieldValueTest_ThrowsArgumentNullExceptionForNullEvent()
        {
            CustomFieldValueStagedEvent customFieldValueStagedEvent = null;

            CustomFieldValueCreationService service = GetCustomFieldValueCreationService(out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService);

            var exception = Assert.Throws<ArgumentNullException>(() => service.SetCustomFieldValue(customFieldValueStagedEvent));
            Assert.Equal($"Event or Event Data is null, Event: {JsonConvert.SerializeObject(customFieldValueStagedEvent)} (Parameter 'customFieldValueStagedEvent')", exception.Message);
        }

        [Fact]
        public void SetCustomFieldValueTest_ThrowsArgumentNullExceptionForNullEventData()
        {
            CustomFieldValueStagedEvent customFieldValueStagedEvent = new CustomFieldValueStagedEvent
            {
                Data = null
            };

            CustomFieldValueCreationService service = GetCustomFieldValueCreationService(out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService);

            var exception = Assert.Throws<ArgumentNullException>(() => service.SetCustomFieldValue(customFieldValueStagedEvent));
            Assert.Equal($"Event or Event Data is null, Event: {JsonConvert.SerializeObject(customFieldValueStagedEvent)} (Parameter 'customFieldValueStagedEvent')", exception.Message);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void SetCustomFieldValueTest_Successful(bool setCustomFieldValue)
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

            CustomFieldValueCreationService service = GetCustomFieldValueCreationService(out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService);

            mockActiveCampaignService.Setup(s => s.SetCustomFieldValue(customFieldValueStagedEvent.Data.ExternalIntegrationId, It.Is<ActiveCampaignCustomFieldValue>(v => TestHelper.Compare(v, customFieldValue)))).Returns(setCustomFieldValue);

            var successful = service.SetCustomFieldValue(customFieldValueStagedEvent);

            Assert.Equal(setCustomFieldValue, successful);
        }

        private CustomFieldValueCreationService GetCustomFieldValueCreationService(out Mock<IActiveCampaignService> mockActiveCampaignService, out Mock<ILoggingService> mockLoggingService, out Mock<IEventGridService> mockEventGridService)
        {
            mockActiveCampaignService = new Mock<IActiveCampaignService>();
            mockLoggingService = new Mock<ILoggingService>();
            mockEventGridService = new Mock<IEventGridService>();
            return new CustomFieldValueCreationService(mockActiveCampaignService.Object, mockLoggingService.Object, mockEventGridService.Object, null, null);
        }
    }
}
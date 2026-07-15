using Xunit;
using EDDY.IS.EmailMarketingIntegrator.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;
using Moq;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Exceptions;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services.Tests
{
    public class ActiveCampaignExternalIntegrationServiceTests
    {
        [Fact]
        public void GetExternalIntegrationByInstitutionIdTest_ThrowsArgumentExceptionForInvalidInstitutionId()
        {
            int institutionId = 0;
            var service = GetActiveCampaignExternalIntegrationService(out Mock<IExternalIntegrationRepository> mockExternalIntegrationRepository, out Mock<ILoggingService> mockLoggingService);
            
            Assert.Throws<ArgumentException>(() => service.GetExternalIntegrationByInstitutionId(institutionId));
        }

        [Fact]
        public void GetExternalIntegrationByInstitutionIdTest_LogsExternalIntegrationNotFound()
        {
            int institutionId = 2;

            IExternalIntegration externalIntegration = null;

            var service = GetActiveCampaignExternalIntegrationService(out Mock<IExternalIntegrationRepository> mockExternalIntegrationRepository, out Mock<ILoggingService> mockLoggingService);
            mockExternalIntegrationRepository.Setup(r => r.GetExternalIntegrationByInstitutionId(institutionId)).Returns(externalIntegration);

            service.GetExternalIntegrationByInstitutionId(institutionId);

            mockLoggingService.Verify(s => s.LogMessage(LogCategory.Warning, $"ActiveCampaign ExternalIntegration Not Found, {nameof(institutionId)}: {institutionId}"), Times.Once);
        }

        [Fact]
        public void GetExternalIntegrationByInstitutionIdTest()
        {
            int institutionId = 2;

            var activeCampaignExternalIntegration = new ActiveCampaignExternalIntegration
            {
                ExternalIntegrationId = 1,
                InstitutionId = institutionId,
                APIKey = "056bb78feeedb660adebca9f53f81e31c612ac1ac7b4c99e79494d71725d01ca8ca1caf6",
                AccountName = "TestSchool"
            };

            var service = GetActiveCampaignExternalIntegrationService(out Mock<IExternalIntegrationRepository> mockExternalIntegrationRepository, out Mock<ILoggingService> mockLoggingService);
            mockExternalIntegrationRepository.Setup(r => r.GetExternalIntegrationByInstitutionId(institutionId)).Returns(activeCampaignExternalIntegration);

            var result = service.GetExternalIntegrationByInstitutionId(institutionId);

            Assert.Equal(activeCampaignExternalIntegration, result);
        }

        [Fact]
        public void GetExternalIntegrationByIdTest_ThrowsArgumentExceptionForInvalidInstitutionId()
        {
            int externalIntegrationId = 0;
            var service = GetActiveCampaignExternalIntegrationService(out Mock<IExternalIntegrationRepository> mockExternalIntegrationRepository, out Mock<ILoggingService> mockLoggingService);

            Assert.Throws<ArgumentException>(() => service.GetExternalIntegrationById(externalIntegrationId));
        }

        [Fact]
        public void GetExternalIntegrationByIdTest_LogsExternalIntegrationNotFound()
        {
            int externalIntegrationId = 1;
            IExternalIntegration externalIntegration = null;

            var service = GetActiveCampaignExternalIntegrationService(out Mock<IExternalIntegrationRepository> mockExternalIntegrationRepository, out Mock<ILoggingService> mockLoggingService);
            mockExternalIntegrationRepository.Setup(r => r.GetExternalIntegrationById(externalIntegrationId)).Returns(externalIntegration);

            service.GetExternalIntegrationById(externalIntegrationId);

            mockLoggingService.Verify(s => s.LogMessage(LogCategory.Warning, $"ActiveCampaign ExternalIntegration Not Found, {nameof(externalIntegrationId)}: {externalIntegrationId}"), Times.Once);
        }

        [Fact]
        public void GetExternalIntegrationByIdTest()
        {
            int externalIntegrationId = 1;

            var activeCampaignExternalIntegration = new ActiveCampaignExternalIntegration
            {
                ExternalIntegrationId = 1,
                InstitutionId = 2,
                APIKey = "056bb78feeedb660adebca9f53f81e31c612ac1ac7b4c99e79494d71725d01ca8ca1caf6",
                AccountName = "TestSchool"
            };

            var service = GetActiveCampaignExternalIntegrationService(out Mock<IExternalIntegrationRepository> mockExternalIntegrationRepository, out Mock<ILoggingService> mockLoggingService);
            mockExternalIntegrationRepository.Setup(r => r.GetExternalIntegrationById(externalIntegrationId)).Returns(activeCampaignExternalIntegration);

            var result = service.GetExternalIntegrationById(externalIntegrationId);

            Assert.Equal(activeCampaignExternalIntegration, result);
        }

        private ActiveCampaignExternalIntegrationService GetActiveCampaignExternalIntegrationService(out Mock<IExternalIntegrationRepository> mockExternalIntegrationRepository, out Mock<ILoggingService> mockLoggingService)
        {
            mockExternalIntegrationRepository = new Mock<IExternalIntegrationRepository>();
            mockLoggingService = new Mock<ILoggingService>();

            return new ActiveCampaignExternalIntegrationService(mockExternalIntegrationRepository.Object, mockLoggingService.Object, null);
        }
    }
}
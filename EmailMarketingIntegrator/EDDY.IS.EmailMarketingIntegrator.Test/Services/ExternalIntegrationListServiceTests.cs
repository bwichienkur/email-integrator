using Xunit;
using EDDY.IS.EmailMarketingIntegrator.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;
using Moq;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using FluentAssertions;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services.Tests
{
    public class ExternalIntegrationListServiceTests
    {
        [Fact]
        public void GetExternalIntegrationListsTest_ArgumentException()
        {
            int externalIntegrationId = 0;

            var service = GetExternalIntegrationListService(out Mock<IExternalIntegrationListRepository> mockExternalIntegrationListRepository, out Mock<ILoggingService> mockLoggingService);

            var exception = Assert.Throws<ArgumentException>(() => service.GetExternalIntegrationLists(externalIntegrationId));
            Assert.Equal("Invalid ExternalIntegrationId Passed.", exception.Message);
        }

        [Fact]
        public void GetExternalIntegrationListsTest_Successful()
        {
            int externalIntegrationId = 100;
            var mockExternalIntegrationLists = new List<ExternalIntegrationList>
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

            var service = GetExternalIntegrationListService(out Mock<IExternalIntegrationListRepository> mockExternalIntegrationListRepository, out Mock<ILoggingService> mockLoggingService);

            mockExternalIntegrationListRepository.Setup(r => r.GetExternalIntegrationLists(externalIntegrationId)).Returns(mockExternalIntegrationLists);

            var externalIntegrationLists = service.GetExternalIntegrationLists(externalIntegrationId);

            externalIntegrationLists.Should().BeEquivalentTo(mockExternalIntegrationLists);
        }

        [Fact]
        public void GetExternalIntegrationListsTest_Unsuccessful()
        {
            int externalIntegrationId = 100;
            List<ExternalIntegrationList> mockExternalIntegrationLists = null;

            var service = GetExternalIntegrationListService(out Mock<IExternalIntegrationListRepository> mockExternalIntegrationListRepository, out Mock<ILoggingService> mockLoggingService);
            mockExternalIntegrationListRepository.Setup(r => r.GetExternalIntegrationLists(externalIntegrationId)).Returns(mockExternalIntegrationLists);

            var externalIntegrationLists = service.GetExternalIntegrationLists(externalIntegrationId);

            mockLoggingService.Verify(s => s.LogMessage(LogCategory.Warning, $"No lists found for ExternalIntegrationId: {externalIntegrationId}"), Times.Once);
            externalIntegrationLists.Should().BeEquivalentTo(new List<ExternalIntegrationList>());
        }

        private ExternalIntegrationListService GetExternalIntegrationListService(out Mock<IExternalIntegrationListRepository> mockExternalIntegrationListRepository, out Mock<ILoggingService> mockLoggingService)
        {
            mockExternalIntegrationListRepository = new Mock<IExternalIntegrationListRepository>();
            mockLoggingService = new Mock<ILoggingService>();
            return new ExternalIntegrationListService(mockExternalIntegrationListRepository.Object, mockLoggingService.Object);
        }
    }
}
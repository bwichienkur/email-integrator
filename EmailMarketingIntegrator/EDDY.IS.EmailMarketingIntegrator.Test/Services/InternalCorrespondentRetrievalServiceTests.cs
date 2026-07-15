using Xunit;
using EDDY.IS.EmailMarketingIntegrator.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using Moq;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Exceptions;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services.Tests
{
    public class InternalCorrespondentRetrievalServiceTests
    {
        [Fact]
        public void GetCorrespondentTest()
        {
            var correspondent = new Correspondent
            {
                CorrespondentId = 123,
                ExternalCorrespondentId = 456,
                ExternalIntegrationId = 100,
                LeadId = 789
            };

            var service = GetInternalCorrespondentRetrievalService(out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService);
            mockCorrespondentRepository.Setup(r => r.GetCorrespondent(correspondent.CorrespondentId)).Returns(correspondent);

            var result = service.GetCorrespondent(correspondent.CorrespondentId);

            Assert.Equal(correspondent, result);
        }

        [Fact]
        public void GetCorrespondentTest_ThrowsCorrespondentNotFoundException()
        {
            int correspondentId = 123;
            Correspondent correspondent = null;

            var service = GetInternalCorrespondentRetrievalService(out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService);
            mockCorrespondentRepository.Setup(r => r.GetCorrespondent(correspondentId)).Returns(correspondent);


            var exception = Assert.Throws<CorrespondentNotFoundException>(() => service.GetCorrespondent(correspondentId));
            Assert.Equal($"Correspondent Not Found, CorrespondentId: {correspondentId}", exception.Message);
        }


        private InternalCorrespondentRetrievalService GetInternalCorrespondentRetrievalService(out Mock<ICorrespondentRepository> mockCorrespondentRepository, out Mock<ILoggingService> mockLoggingService)
        {
            mockCorrespondentRepository = new Mock<ICorrespondentRepository>();
            mockLoggingService = new Mock<ILoggingService>();
            return new InternalCorrespondentRetrievalService(mockCorrespondentRepository.Object, mockLoggingService.Object);
        }
    }
}
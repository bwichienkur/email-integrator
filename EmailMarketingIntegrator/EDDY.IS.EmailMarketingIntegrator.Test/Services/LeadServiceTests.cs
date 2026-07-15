using Xunit;
using EDDY.IS.EmailMarketingIntegrator.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;
using Moq;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Core.Exceptions;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services.Tests
{
    public class LeadServiceTests
    {
        [Fact]
        public void GetLeadTest_ThrowsLeadNotFoundExceptionWhenLeadNotReturnedFromRepository()
        {
            long leadId = 1234;
            Entities.Lead lead = null;
            string expectedExceptionMessage = $"ISLeadId: {leadId}";
            var mockLeadRepository = new Mock<ILeadRepository>();
            mockLeadRepository.Setup(r => r.GetLeadByISLeadId(leadId)).Returns(lead);
            var leadService = new LeadService(mockLeadRepository.Object);

            var exception = Assert.Throws<LeadNotFoundException>(() => leadService.GetLeadByISLeadId(leadId));
            Assert.Equal(expectedExceptionMessage, exception.Message);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        public void GetLeadTest_ThrowsArgumentExceptionWhenLeadIdInvalid(decimal isLeadId)
        {
            var mockLeadRepository = new Mock<ILeadRepository>();
            var leadService = new LeadService(mockLeadRepository.Object);

            var exception = Assert.Throws<ArgumentException>(() => leadService.GetLeadByISLeadId(isLeadId));
            Assert.Equal($"Invalid ISLeadId Passed. (Parameter '{nameof(isLeadId)}')", exception.Message);
        }

        [Fact]
        public void GetLeadTest_ReturnsLead()
        {
            long leadId = 1234;
            Entities.Lead expectedLead = new Entities.Lead
            {
                LeadId = leadId,
                FirstName = "test",
                LastName = "tester",
                Email = "test@test.com"
            };

            var mockLeadRepository = new Mock<ILeadRepository>();
            mockLeadRepository.Setup(r => r.GetLeadByISLeadId(leadId)).Returns(expectedLead);
            var leadService = new LeadService(mockLeadRepository.Object);
            var actualLead = leadService.GetLeadByISLeadId(leadId);

            Assert.Equal(expectedLead, actualLead);
        }
    }
}
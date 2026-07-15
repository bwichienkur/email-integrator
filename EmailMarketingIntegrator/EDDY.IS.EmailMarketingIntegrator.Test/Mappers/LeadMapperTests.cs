using Xunit;
using EDDY.IS.EmailMarketingIntegrator.Data.Mappers;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Mappers.Tests
{
    public class LeadMapperTests
    {
        [Fact]
        public void MapTest_ReturnsNullWhenLeadIsNull()
        {
            var leadMapper = GetLeadMapper();
            Context.Lead lead = null;

            var leadEntity = leadMapper.Map(lead);

            Assert.Null(leadEntity);
        }

        [Theory]
        [InlineData(123)]
        public void MapTest_LeadIdMapped(int leadId)
        {
            var leadMapper = GetLeadMapper();
            var lead = GetTestLead();
            lead.LeadId = leadId;

            var leadEntity = leadMapper.Map(lead);

            Assert.Equal(leadId, leadEntity.LeadId);
        }

        [Fact]
        public void MapTest_ISLeadIdMapped()
        {
            decimal isLeadId = 456;
            var leadMapper = GetLeadMapper();
            var lead = GetTestLead();
            lead.IsleadId = isLeadId;

            var leadEntity = leadMapper.Map(lead);

            Assert.Equal(isLeadId, leadEntity.ISLeadId);
        }

        [Fact]
        public void MapTest_NullISLeadIdMapped()
        {
            decimal? isLeadId = 0;
            var leadMapper = GetLeadMapper();
            var lead = GetTestLead();
            lead.IsleadId = null;

            var leadEntity = leadMapper.Map(lead);

            Assert.Equal(isLeadId, leadEntity.ISLeadId);
        }

        [Theory]
        [InlineData("test")]
        public void MapTest_FirstNameMapped(string firstName)
        {
            var leadMapper = GetLeadMapper();
            var lead = GetTestLead();
            lead.FirstName = firstName;

            var leadEntity = leadMapper.Map(lead);

            Assert.Equal(firstName, leadEntity.FirstName);
        }

        [Theory]
        [InlineData("tester")]
        public void MapTest_LastNameMapped(string lastName)
        {
            var leadMapper = GetLeadMapper();
            var lead = GetTestLead();
            lead.LastName = lastName;

            var leadEntity = leadMapper.Map(lead);

            Assert.Equal(lastName, leadEntity.LastName);
        }

        [Theory]
        [InlineData("test@gmail.com")]
        public void MapTest_EmailMapped(string email)
        {
            var leadMapper = GetLeadMapper();
            var lead = GetTestLead();
            lead.Email = email;

            var leadEntity = leadMapper.Map(lead);

            Assert.Equal(email, leadEntity.Email);
        }

        [Theory]
        [InlineData("5611234567")]
        public void MapTest_PhoneMapped(string phone)
        {
            var leadMapper = GetLeadMapper();
            var lead = GetTestLead();
            lead.Phone1 = phone;

            var leadEntity = leadMapper.Map(lead);

            Assert.Equal(phone, leadEntity.Phone1);
        }

        [Theory]
        [InlineData(567)]
        public void MapTest_InstitutionIdMapped(int institutionId)
        {
            var leadMapper = GetLeadMapper();
            var lead = GetTestLead();
            lead.InstitutionId = institutionId;

            var leadEntity = leadMapper.Map(lead);

            Assert.Equal(institutionId, leadEntity.InstitutionId);
        }

        private LeadMapper GetLeadMapper()
        {
            return new LeadMapper();
        }

        private Context.Lead GetTestLead()
        {
            return new Context.Lead();
        }
    }
}
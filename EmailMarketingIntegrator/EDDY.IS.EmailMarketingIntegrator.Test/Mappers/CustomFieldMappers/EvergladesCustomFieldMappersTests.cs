using Xunit;
using EDDY.IS.EmailMarketingIntegrator.Data.Mappers.CustomFieldMappers;
using System;
using System.Collections.Generic;
using System.Text;
using EDDY.IS.EmailMarketingIntegrator.Data.Context;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities.CustomFields;
using EDDY.IS.EmailMarketingIntegrator.Data.Mappers.CustomFields;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Mappers.CustomFieldMappers.Tests
{
    public class EvergladesCustomFieldMappersTests
    {
        [Fact]
        public void MapTest_ReturnsNullWhenViewIsNull()
        {
            VwEvergladesActiveCampaignCustomFieldValues customFieldValues = null;

            var mapper = new EvergladesCustomFieldMapper();
            EvergladesCustomFields evergladesCustomFields = mapper.Map(customFieldValues);

            Assert.Null(evergladesCustomFields);
        }

        [Fact]
        public void MapTest_LeadID()
        {
            long leadId = 123456;
            VwEvergladesActiveCampaignCustomFieldValues customFieldValues = new VwEvergladesActiveCampaignCustomFieldValues { LeadId = leadId };

            var mapper = new EvergladesCustomFieldMapper();
            EvergladesCustomFields evergladesCustomFields = mapper.Map(customFieldValues);

            Assert.Equal(leadId.ToString(), evergladesCustomFields.LeadID);
        }

        [Fact]
        public void MapTest_Organization()
        {
            string institutionName = "Everglades";
            VwEvergladesActiveCampaignCustomFieldValues customFieldValues = new VwEvergladesActiveCampaignCustomFieldValues { InstitutionName = institutionName };

            var mapper = new EvergladesCustomFieldMapper();
            EvergladesCustomFields evergladesCustomFields = mapper.Map(customFieldValues);

            Assert.Equal(institutionName, evergladesCustomFields.Organization);
        }

        [Fact]
        public void MapTest_LocationID()
        {
            int campusId = 1;
            VwEvergladesActiveCampaignCustomFieldValues customFieldValues = new VwEvergladesActiveCampaignCustomFieldValues { CampusId = campusId };

            var mapper = new EvergladesCustomFieldMapper();
            EvergladesCustomFields evergladesCustomFields = mapper.Map(customFieldValues);

            Assert.Equal(campusId.ToString(), evergladesCustomFields.LocationID);
        }

        [Fact]
        public void MapTest_LocationName()
        {
            string campusName = "Boca Raton - Everglades";
            VwEvergladesActiveCampaignCustomFieldValues customFieldValues = new VwEvergladesActiveCampaignCustomFieldValues { CampusName = campusName };

            var mapper = new EvergladesCustomFieldMapper();
            EvergladesCustomFields evergladesCustomFields = mapper.Map(customFieldValues);

            Assert.Equal(campusName.ToString(), evergladesCustomFields.Location);
        }

        [Fact]
        public void MapTest_LeadState()
        {
            VwEvergladesActiveCampaignCustomFieldValues customFieldValues = new VwEvergladesActiveCampaignCustomFieldValues();

            var mapper = new EvergladesCustomFieldMapper();
            EvergladesCustomFields evergladesCustomFields = mapper.Map(customFieldValues);

            Assert.Equal("Delivered", evergladesCustomFields.LeadState);
        }

        [Fact]
        public void MapTest_LeadStatus()
        {
            VwEvergladesActiveCampaignCustomFieldValues customFieldValues = new VwEvergladesActiveCampaignCustomFieldValues();

            var mapper = new EvergladesCustomFieldMapper();
            EvergladesCustomFields evergladesCustomFields = mapper.Map(customFieldValues);

            Assert.Equal("Ok", evergladesCustomFields.LeadStatus);
        }

        [Fact]
        public void MapTest_DayPhone()
        {
            string phone1 = "5616356641";
            VwEvergladesActiveCampaignCustomFieldValues customFieldValues = new VwEvergladesActiveCampaignCustomFieldValues { Phone1 = phone1 };

            var mapper = new EvergladesCustomFieldMapper();
            EvergladesCustomFields evergladesCustomFields = mapper.Map(customFieldValues);

            Assert.Equal(phone1, evergladesCustomFields.DayPhone);
        }

        [Fact]
        public void MapTest_Address1()
        {
            string address1 = "123 straight rd";
            VwEvergladesActiveCampaignCustomFieldValues customFieldValues = new VwEvergladesActiveCampaignCustomFieldValues { Address1 = address1 };

            var mapper = new EvergladesCustomFieldMapper();
            EvergladesCustomFields evergladesCustomFields = mapper.Map(customFieldValues);

            Assert.Equal(address1, evergladesCustomFields.Address1);
        }

        [Fact]
        public void MapTest_State()
        {
            string state = "FL";
            VwEvergladesActiveCampaignCustomFieldValues customFieldValues = new VwEvergladesActiveCampaignCustomFieldValues { StateProvince = state };

            var mapper = new EvergladesCustomFieldMapper();
            EvergladesCustomFields evergladesCustomFields = mapper.Map(customFieldValues);

            Assert.Equal(state, evergladesCustomFields.State);
        }

        [Fact]
        public void MapTest_ZipCode()
        {
            string postalCode = "33467";
            VwEvergladesActiveCampaignCustomFieldValues customFieldValues = new VwEvergladesActiveCampaignCustomFieldValues { PostalCode = postalCode };

            var mapper = new EvergladesCustomFieldMapper();
            EvergladesCustomFields evergladesCustomFields = mapper.Map(customFieldValues);

            Assert.Equal(postalCode, evergladesCustomFields.ZipCode);
        }

        [Fact]
        public void MapTest_Country()
        {
            string country = "US";
            VwEvergladesActiveCampaignCustomFieldValues customFieldValues = new VwEvergladesActiveCampaignCustomFieldValues { CountryCode = country };

            var mapper = new EvergladesCustomFieldMapper();
            EvergladesCustomFields evergladesCustomFields = mapper.Map(customFieldValues);

            Assert.Equal(country, evergladesCustomFields.Country);
        }

        [Fact]
        public void MapTest_Program()
        {
            string program = "Computer Science";
            VwEvergladesActiveCampaignCustomFieldValues customFieldValues = new VwEvergladesActiveCampaignCustomFieldValues { ProgramName = program };

            var mapper = new EvergladesCustomFieldMapper();
            EvergladesCustomFields evergladesCustomFields = mapper.Map(customFieldValues);

            Assert.Equal(program, evergladesCustomFields.Program);
        }

        [Fact]
        public void MapTest_GradYear()
        {
            int gradYear = 1997;
            VwEvergladesActiveCampaignCustomFieldValues customFieldValues = new VwEvergladesActiveCampaignCustomFieldValues { YearHighestEduCompleted = gradYear };

            var mapper = new EvergladesCustomFieldMapper();
            EvergladesCustomFields evergladesCustomFields = mapper.Map(customFieldValues);

            Assert.Equal(gradYear.ToString(), evergladesCustomFields.GradYear);
        }

        [Fact]
        public void MapTest_DateCreated()
        {
            var currentDate = DateTime.Now;
            VwEvergladesActiveCampaignCustomFieldValues customFieldValues = new VwEvergladesActiveCampaignCustomFieldValues { CreatedDate = currentDate };

            var mapper = new EvergladesCustomFieldMapper();
            EvergladesCustomFields evergladesCustomFields = mapper.Map(customFieldValues);

            Assert.Equal(currentDate.ToString("MM/dd/yyyy h:mm tt"), evergladesCustomFields.DateCreated);
        }
    }
}
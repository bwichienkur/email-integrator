using Xunit;
using EDDY.IS.EmailMarketingIntegrator.Core.Mappers;
using System;
using System.Collections.Generic;
using System.Text;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities.CustomFields;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using FluentAssertions;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Mappers.Tests
{
    public class EvergladesCustomFieldValuesMapperTests
    {
        private readonly string _contactId = "12";

        [Fact]
        public void MapTest_NullEvergladesCustomFields()
        {
            EvergladesCustomFields evergladesCustomFields = null;
            IEnumerable<ActiveCampaignCustomField> customFields = GetTestActiveCampaignCustomFields();
            IEnumerable<ActiveCampaignCustomFieldValue> expectedResult = new ActiveCampaignCustomFieldValue[0];
            var service = new EvergladesCustomFieldValuesMapper(_contactId, customFields, evergladesCustomFields);

            var customFieldValues = service.Map();

            customFieldValues.Should().BeEquivalentTo(expectedResult);
        }

        [Fact]
        public void MapTest_NullCustomFields()
        {
            EvergladesCustomFields evergladesCustomFields = GetTestEvergladesCustomFields();
            IEnumerable<ActiveCampaignCustomField> customFields = null;
            IEnumerable<ActiveCampaignCustomFieldValue> expectedResult = new ActiveCampaignCustomFieldValue[0];
            var service = new EvergladesCustomFieldValuesMapper(_contactId, customFields, evergladesCustomFields);

            var customFieldValues = service.Map();

            customFieldValues.Should().BeEquivalentTo(expectedResult);
        }

        [Fact]
        public void MapTest()
        {
            EvergladesCustomFields evergladesCustomFields = GetTestEvergladesCustomFields();
            IEnumerable<ActiveCampaignCustomField> customFields = GetTestActiveCampaignCustomFields();
            IEnumerable<ActiveCampaignCustomFieldValue> expectedResult = GetTestActiveCampaignCustomFieldValues(evergladesCustomFields);
            var service = new EvergladesCustomFieldValuesMapper(_contactId, customFields, evergladesCustomFields);

            var customFieldValues = service.Map();

            customFieldValues.Should().BeEquivalentTo(expectedResult);
        }

        private EvergladesCustomFields GetTestEvergladesCustomFields()
        {
            return new EvergladesCustomFields
            {
                LeadID = "34",
                Organization = "Everglades",
                LocationID = "56",
                Location = "Boca Raton - Everglades",
                LeadState = "Delivered",
                LeadStatus = "Ok",
                DayPhone = "5611234567",
                Address1 = "1234 straight rd",
                City = "Wellington",
                State = "FL",
                ZipCode = "33411",
                Country = "US",
                Program = "Computer Science",
                GradYear = "1998",
                IsTest = "False",
                DateCreated = "5/1/2020"
            };
        }

        private IEnumerable<ActiveCampaignCustomField> GetTestActiveCampaignCustomFields()
        {
            return new ActiveCampaignCustomField[]
            {
                new ActiveCampaignCustomField { Id = "1", Title = "LeadID" },
                new ActiveCampaignCustomField { Id = "2", Title = "Organization" },
                new ActiveCampaignCustomField { Id = "3", Title = "LocationID" },
                new ActiveCampaignCustomField { Id = "4", Title = "Location" },
                new ActiveCampaignCustomField { Id = "5", Title = "LeadState" },
                new ActiveCampaignCustomField { Id = "6", Title = "LeadStatus" },
                new ActiveCampaignCustomField { Id = "7", Title = "DayPhone" },
                new ActiveCampaignCustomField { Id = "8", Title = "Address1" },
                new ActiveCampaignCustomField { Id = "9", Title = "City" },
                new ActiveCampaignCustomField { Id = "10", Title = "State" },
                new ActiveCampaignCustomField { Id = "11", Title = "ZipCode" },
                new ActiveCampaignCustomField { Id = "12", Title = "Country" },
                new ActiveCampaignCustomField { Id = "13", Title = "Program" },
                new ActiveCampaignCustomField { Id = "14", Title = "GradYear" },
                new ActiveCampaignCustomField { Id = "15", Title = "IsTest" },
                new ActiveCampaignCustomField { Id = "16", Title = "DateCreated" },
            };
        }

        private IEnumerable<ActiveCampaignCustomFieldValue> GetTestActiveCampaignCustomFieldValues(EvergladesCustomFields evergladesCustomFields)
        {
            return new ActiveCampaignCustomFieldValue[]
            {
                new ActiveCampaignCustomFieldValue { Contact = _contactId, Field = "1", Value = evergladesCustomFields.LeadID },
                new ActiveCampaignCustomFieldValue { Contact = _contactId, Field = "2", Value = evergladesCustomFields.Organization },
                new ActiveCampaignCustomFieldValue { Contact = _contactId, Field = "3", Value = evergladesCustomFields.LocationID },
                new ActiveCampaignCustomFieldValue { Contact = _contactId, Field = "4", Value = evergladesCustomFields.Location },
                new ActiveCampaignCustomFieldValue { Contact = _contactId, Field = "5", Value = evergladesCustomFields.LeadState },
                new ActiveCampaignCustomFieldValue { Contact = _contactId, Field = "6", Value = evergladesCustomFields.LeadStatus },
                new ActiveCampaignCustomFieldValue { Contact = _contactId, Field = "7", Value = evergladesCustomFields.DayPhone },
                new ActiveCampaignCustomFieldValue { Contact = _contactId, Field = "8", Value = evergladesCustomFields.Address1 },
                new ActiveCampaignCustomFieldValue { Contact = _contactId, Field = "9", Value = evergladesCustomFields.City },
                new ActiveCampaignCustomFieldValue { Contact = _contactId, Field = "10", Value = evergladesCustomFields.State },
                new ActiveCampaignCustomFieldValue { Contact = _contactId, Field = "11", Value = evergladesCustomFields.ZipCode },
                new ActiveCampaignCustomFieldValue { Contact = _contactId, Field = "12", Value = evergladesCustomFields.Country },
                new ActiveCampaignCustomFieldValue { Contact = _contactId, Field = "13", Value = evergladesCustomFields.Program },
                new ActiveCampaignCustomFieldValue { Contact = _contactId, Field = "14", Value = evergladesCustomFields.GradYear },
                new ActiveCampaignCustomFieldValue { Contact = _contactId, Field = "15", Value = evergladesCustomFields.IsTest },
                new ActiveCampaignCustomFieldValue { Contact = _contactId, Field = "16", Value = evergladesCustomFields.DateCreated },
            };
        }
    }
}
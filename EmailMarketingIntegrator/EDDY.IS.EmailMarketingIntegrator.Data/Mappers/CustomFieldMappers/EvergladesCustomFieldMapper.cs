using EDDY.IS.EmailMarketingIntegrator.Core.Entities.CustomFields;
using EDDY.IS.EmailMarketingIntegrator.Data.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Mappers.CustomFields
{
    public class EvergladesCustomFieldMapper
    {
        public EvergladesCustomFields Map(VwEvergladesActiveCampaignCustomFieldValues customFieldView)
        {
            EvergladesCustomFields evergladesCustomFields = null;

            if (customFieldView != null)
            {
                evergladesCustomFields = new EvergladesCustomFields
                {
                    LeadID = customFieldView.LeadId.ToString(),
                    Organization = customFieldView.InstitutionName,
                    Location = customFieldView.CampusName,
                    LocationID = customFieldView.CampusId.ToString(),
                    DayPhone = customFieldView.Phone1,
                    Address1 = customFieldView.Address1,
                    City = customFieldView.City,
                    State = customFieldView.StateProvince,
                    ZipCode = customFieldView.PostalCode,
                    Country = customFieldView.CountryCode,
                    Program = customFieldView.ProgramName,
                    GradYear = customFieldView.YearHighestEduCompleted?.ToString(),
                    IsTest = customFieldView.IsTest.ToString(),
                    DateCreated = customFieldView.CreatedDate.ToString("MM/dd/yyyy h:mm tt"),
                    LeadState = "Delivered",
                    LeadStatus = "Ok"
                }; 
            }

            return evergladesCustomFields;
        }
    }
}

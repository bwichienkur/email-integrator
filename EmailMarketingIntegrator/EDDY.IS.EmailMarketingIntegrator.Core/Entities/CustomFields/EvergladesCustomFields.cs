using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Entities.CustomFields
{
    public class EvergladesCustomFields : IActiveCampaignInstitutionCustomFields
    {
        public string LeadID { get; set; }
        public string Organization { get; set; }
        public string LocationID { get; set; }
        public string Location { get; set; }
        public string LeadState { get; set; }
        public string LeadStatus { get; set; }
        public string DayPhone { get; set; }
        public string Address1 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string Country { get; set; }
        public string Program { get; set; }
        public string GradYear { get; set; }
        public string IsTest { get; set; }
        public string DateCreated { get; set; }
    }
}

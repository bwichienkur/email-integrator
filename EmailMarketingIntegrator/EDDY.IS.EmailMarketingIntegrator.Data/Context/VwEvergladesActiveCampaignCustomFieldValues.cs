using System;
using System.Collections.Generic;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Context
{
    public partial class VwEvergladesActiveCampaignCustomFieldValues
    {
        public long LeadId { get; set; }
        public string Phone1 { get; set; }
        public string Address1 { get; set; }
        public string City { get; set; }
        public string StateProvince { get; set; }
        public string PostalCode { get; set; }
        public string CountryCode { get; set; }
        public bool IsTest { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? YearHighestEduCompleted { get; set; }
        public string InstitutionName { get; set; }
        public int CampusId { get; set; }
        public string CampusName { get; set; }
        public string ProgramName { get; set; }
    }
}

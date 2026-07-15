using System;
using System.Collections.Generic;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Context
{
    public class VwCHCPActiveCampaignCustomFieldValues
    {
        public DateTime CreateDate { get; set; }
        public long LeadID { get; set; }
        public decimal ISLeadID { get; set; }
        public string ZipCode { get; set; }
        public string State { get; set; }
        public string Program { get; set; }
        public string DegreeType { get; set; }
        public string Campus { get; set; }
        public string Modality { get; set; }
        public string Phone1 { get; set; }
        public string LeadSource { get; set; }
    }
}

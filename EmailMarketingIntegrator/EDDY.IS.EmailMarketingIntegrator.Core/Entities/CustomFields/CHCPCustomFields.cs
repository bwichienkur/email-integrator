using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Entities.CustomFields
{
    public class CHCPCustomFields : IActiveCampaignInstitutionCustomFields
    {
        public string CreateDate { get; set; }
        public string LeadID { get; set; }
        public string ISLeadID { get; set; }
        public string ZipCode { get; set; }
        public string State { get; set; }
        public string Program { get; set; }
        public string DegreeType { get; set; }
        public string Campus { get; set; }
        public string Modality { get; set; }
        public string LeadSource { get; set; }
        public string DupePhoneNumber { get; set; }

    }
}

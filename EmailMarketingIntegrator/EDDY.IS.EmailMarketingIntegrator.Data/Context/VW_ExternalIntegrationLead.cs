using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Context
{
    public class VW_ExternalIntegrationLead
    {
        public long LeadId { get; set; }
        public string Email { get; set; }
        public int InstitutionId { get; set; }
        public int ExternalIntegrationId { get; set; }
        public string CreateSPName { get; set; }
        public string UpdateSPName { get; set; }
        public int? ExternalCorrespondentId { get; set; }
        public int? CorrespondentId { get; set; }
        public string Phone1 { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public decimal? ISLeadId { get; set; }
    }
}

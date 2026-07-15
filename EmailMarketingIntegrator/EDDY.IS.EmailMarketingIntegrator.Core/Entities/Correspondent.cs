using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Entities
{
    public class Correspondent
    {
        public int CorrespondentId { get; set; }
        public long LeadId { get; set; }
        public int ExternalCorrespondentId { get; set; }
        public int ExternalIntegrationId { get; set; }
    }
}

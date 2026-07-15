using System;
using System.Collections.Generic;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Context
{
    public partial class Correspondent
    {
        public int CorrespondentId { get; set; }
        public long LeadId { get; set; }
        public int ExternalCorrespondentId { get; set; }
        public int ExternalIntegrationId { get; set; }

        public virtual ExternalIntegration ExternalIntegration { get; set; }
        public virtual Lead Lead { get; set; }
    }
}

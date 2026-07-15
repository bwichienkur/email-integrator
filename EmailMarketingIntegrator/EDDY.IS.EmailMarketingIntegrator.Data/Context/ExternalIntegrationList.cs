using System;
using System.Collections.Generic;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Context
{
    public partial class ExternalIntegrationList
    {
        public int ExternalIntegrationId { get; set; }
        public int ExternalListId { get; set; }
        public bool IsEnabled { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }

        public virtual ExternalIntegration ExternalIntegration { get; set; }
    }
}

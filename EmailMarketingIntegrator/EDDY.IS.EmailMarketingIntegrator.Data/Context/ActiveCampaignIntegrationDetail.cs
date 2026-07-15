using System;
using System.Collections.Generic;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Context
{
    public partial class ActiveCampaignIntegrationDetail
    {
        public int ExternalIntegrationId { get; set; }
        public string AccountName { get; set; }
        public string Apikey { get; set; }

        public virtual ExternalIntegration ExternalIntegration { get; set; }
    }
}

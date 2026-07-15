using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Entities
{
    public sealed class ActiveCampaignExternalIntegration : ExternalIntegration
    {
        public string AccountName { get; set; }
        public string APIKey { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;

namespace EDDY.IS.EmailMarketingIntegrator.Core.DTO.Responses
{
    public class ActiveCampaignDuplicateEmailResponse
    {
        public ActiveCampaignContact[] contacts { get; set; }
    }
}

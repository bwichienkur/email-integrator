using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.DTO.Responses
{
    public class ActiveCampaignCreateContactResponse
    {
        public ActiveCampaignContact Contact { get; set; }
        public ActiveCampaignError[] Errors { get; set; }
    }
}

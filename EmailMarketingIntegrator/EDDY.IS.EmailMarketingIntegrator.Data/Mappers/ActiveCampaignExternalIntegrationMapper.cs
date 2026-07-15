using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Mappers
{
    public class ActiveCampaignExternalIntegrationMapper
    {
        public ActiveCampaignExternalIntegration Map(Context.ExternalIntegration externalIntegration, Context.ActiveCampaignIntegrationDetail activeCampaignIntegrationDetail)
        {
            ActiveCampaignExternalIntegration activeCampaignExternalIntegration = null;

            if (externalIntegration is null || activeCampaignIntegrationDetail is null)
                return activeCampaignExternalIntegration;

            activeCampaignExternalIntegration = new ActiveCampaignExternalIntegration
            {
                ExternalIntegrationId = externalIntegration.ExternalIntegrationId,
                InstitutionId = externalIntegration.InstitutionId,
                AccountName = activeCampaignIntegrationDetail.AccountName,
                APIKey = activeCampaignIntegrationDetail.Apikey,
                CreateSPName = externalIntegration.CreateSPName,
                UpdateSPName = externalIntegration.UpdateSPName,
                SendEmptyValues = externalIntegration.SendEmptyValues
            };

            return activeCampaignExternalIntegration;
        }
    }
}

using Xunit;
using EDDY.IS.EmailMarketingIntegrator.Data.Mappers;
using System;
using System.Collections.Generic;
using System.Text;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Mappers.Tests
{
    public class ActiveCampaignExternalIntegrationMapperTests
    {
        [Fact]
        public void MapTest_ReturnsNullWhenExternalIntegrationIsNull()
        {
            Context.ExternalIntegration externalIntegration = null;
            Context.ActiveCampaignIntegrationDetail activeCampaignIntegrationDetail = new Context.ActiveCampaignIntegrationDetail();
            var mapper = new ActiveCampaignExternalIntegrationMapper();

            ActiveCampaignExternalIntegration result = mapper.Map(externalIntegration, activeCampaignIntegrationDetail);

            Assert.Null(result);
        }

        [Fact]
        public void MapTest_ReturnsNullWhenActiveCampaignIntegrationDetailIsNull()
        {
            Context.ExternalIntegration externalIntegration = new Context.ExternalIntegration();
            Context.ActiveCampaignIntegrationDetail activeCampaignIntegrationDetail = null;
            var mapper = new ActiveCampaignExternalIntegrationMapper();

            ActiveCampaignExternalIntegration result = mapper.Map(externalIntegration, activeCampaignIntegrationDetail);

            Assert.Null(result);
        }

        [Fact]
        public void MapTest_ReturnsNullWhenBothParametersAreNull()
        {
            Context.ExternalIntegration externalIntegration = null;
            Context.ActiveCampaignIntegrationDetail activeCampaignIntegrationDetail = null;
            var mapper = new ActiveCampaignExternalIntegrationMapper();

            ActiveCampaignExternalIntegration result = mapper.Map(externalIntegration, activeCampaignIntegrationDetail);

            Assert.Null(result);
        }

        [Fact]
        public void MapTest_ExternalIntegrationIdIsMapped()
        {
            Context.ExternalIntegration externalIntegration = GetTestExternalIntegration();
            Context.ActiveCampaignIntegrationDetail activeCampaignIntegrationDetail = GetTestActiveCampaignIntegrationDetail();
            var mapper = new ActiveCampaignExternalIntegrationMapper();

            ActiveCampaignExternalIntegration result = mapper.Map(externalIntegration, activeCampaignIntegrationDetail);

            Assert.Equal(externalIntegration.ExternalIntegrationId, result.ExternalIntegrationId);
        }

        [Fact]
        public void MapTest_InstitutionIdIsMapped()
        {
            Context.ExternalIntegration externalIntegration = GetTestExternalIntegration();
            Context.ActiveCampaignIntegrationDetail activeCampaignIntegrationDetail = GetTestActiveCampaignIntegrationDetail();
            var mapper = new ActiveCampaignExternalIntegrationMapper();

            ActiveCampaignExternalIntegration result = mapper.Map(externalIntegration, activeCampaignIntegrationDetail);

            Assert.Equal(externalIntegration.InstitutionId, result.InstitutionId);
        }

        [Fact]
        public void MapTest_AccountNameIsMapped()
        {
            Context.ExternalIntegration externalIntegration = GetTestExternalIntegration();
            Context.ActiveCampaignIntegrationDetail activeCampaignIntegrationDetail = GetTestActiveCampaignIntegrationDetail();
            var mapper = new ActiveCampaignExternalIntegrationMapper();

            ActiveCampaignExternalIntegration result = mapper.Map(externalIntegration, activeCampaignIntegrationDetail);

            Assert.Equal(activeCampaignIntegrationDetail.AccountName, result.AccountName);
        }

        [Fact]
        public void MapTest_APIKeyIsMapped()
        {
            Context.ExternalIntegration externalIntegration = GetTestExternalIntegration();
            Context.ActiveCampaignIntegrationDetail activeCampaignIntegrationDetail = GetTestActiveCampaignIntegrationDetail();
            var mapper = new ActiveCampaignExternalIntegrationMapper();

            ActiveCampaignExternalIntegration result = mapper.Map(externalIntegration, activeCampaignIntegrationDetail);

            Assert.Equal(activeCampaignIntegrationDetail.Apikey, result.APIKey);
        }

        private Context.ExternalIntegration GetTestExternalIntegration()
        {
            return new Context.ExternalIntegration
            {
                ExternalIntegrationId = 12,
                InstitutionId = 34
            };
        }

        private Context.ActiveCampaignIntegrationDetail GetTestActiveCampaignIntegrationDetail()
        {
            return new Context.ActiveCampaignIntegrationDetail
            {
                AccountName = "TestAccount",
                Apikey = "056bb78feeedb660adebca9f53f81e31c612ac1ac7b4c99e79494d71725d01ca8ca1caf6"
            };
        }
    }
}
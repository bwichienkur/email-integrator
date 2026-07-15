using Xunit;
using System;
using System.Collections.Generic;
using System.Text;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO;
using Moq;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities.CustomFields;
using EDDY.IS.EmailMarketingIntegrator.Core.Mappers;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Factories.Tests
{
    public class CustomFieldValuesMapperFactoryTests
    {
        [Fact]
        public void GetCustomFieldValuesMapperTest_ReturnsNullForInvalidInsitutionId()
        {
            var customFieldValuesMapperInput = new CustomFieldValuesMapperInput
            {
                InstitutionId = 0,
                ContactId = "1",
                InstitutionCustomFields = new Mock<IActiveCampaignInstitutionCustomFields>().Object,
                CustomFields = new Mock<IEnumerable<ActiveCampaignCustomField>>().Object,
            };

            var factory = new CustomFieldValuesMapperFactory();

            var result = factory.GetCustomFieldValuesMapper(customFieldValuesMapperInput);

            Assert.Null(result);
        }

        [Fact]
        public void GetCustomFieldValuesMapperTest_ReturnsEvergladesCustomFieldMapper()
        {
            var customFieldValuesMapperInput = new CustomFieldValuesMapperInput
            {
                InstitutionId = (int)Institutions.EvergladesUniversity,
                ContactId = "1",
                InstitutionCustomFields = new EvergladesCustomFields(),
                CustomFields = new List<ActiveCampaignCustomField>(),
            };

            var factory = new CustomFieldValuesMapperFactory();

            var result = factory.GetCustomFieldValuesMapper(customFieldValuesMapperInput) as EvergladesCustomFieldValuesMapper;
            
            Assert.NotNull(result);
        }
    }
}
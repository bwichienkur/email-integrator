using EDDY.IS.EmailMarketingIntegrator.Core.DTO;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities.CustomFields;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Factories;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Mappers;
using EDDY.IS.EmailMarketingIntegrator.Core.Mappers;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Factories
{
    public class CustomFieldValuesMapperFactory : ICustomFieldValuesMapperFactory
    {
        public ICustomFieldValuesMapper GetCustomFieldValuesMapper(CustomFieldValuesMapperInput customFieldValuesMapperInput)
        {
            ICustomFieldValuesMapper mapper = null;

            if (customFieldValuesMapperInput.InstitutionId == (int)Institutions.EvergladesUniversity)
            {
                mapper = new EvergladesCustomFieldValuesMapper(customFieldValuesMapperInput.ContactId, customFieldValuesMapperInput.CustomFields, (EvergladesCustomFields)customFieldValuesMapperInput.InstitutionCustomFields);
            }
            else if (customFieldValuesMapperInput.InstitutionId == (int)Institutions.CHCP)
            {
                mapper = new CHCPCustomFieldValuesMapper(customFieldValuesMapperInput.ContactId, customFieldValuesMapperInput.CustomFields, (CHCPCustomFields)customFieldValuesMapperInput.InstitutionCustomFields);
            }
            else
            {
                mapper = new DynamicCustomFieldValuesMapper(customFieldValuesMapperInput.ContactId, customFieldValuesMapperInput.CustomFields, customFieldValuesMapperInput.DynamicCustomFields, customFieldValuesMapperInput.SendEmptyValues);
            }

            return mapper;
        }
    }
}

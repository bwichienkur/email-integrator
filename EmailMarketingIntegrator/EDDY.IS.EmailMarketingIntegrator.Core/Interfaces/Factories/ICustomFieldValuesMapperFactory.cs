using EDDY.IS.EmailMarketingIntegrator.Core.DTO;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Mappers;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Factories
{
    public interface ICustomFieldValuesMapperFactory
    {
        ICustomFieldValuesMapper GetCustomFieldValuesMapper(CustomFieldValuesMapperInput customFieldValuesMapperInput);
    }
}

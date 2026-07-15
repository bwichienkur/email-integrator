using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Mappers
{
    public interface ICustomFieldValuesMapper
    {
        IEnumerable<ActiveCampaignCustomFieldValue> Map();
    }
}

using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services
{
    public interface IExternalIntegrationListService
    {
        public IEnumerable<ExternalIntegrationList> GetExternalIntegrationLists(int externalIntegrationId);
    }
}

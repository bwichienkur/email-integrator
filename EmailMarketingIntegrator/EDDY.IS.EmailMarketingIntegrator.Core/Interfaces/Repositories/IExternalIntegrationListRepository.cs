using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories
{
    public interface IExternalIntegrationListRepository
    {
        public IEnumerable<ExternalIntegrationList> GetExternalIntegrationLists(int externalIntegrationId);
    }
}

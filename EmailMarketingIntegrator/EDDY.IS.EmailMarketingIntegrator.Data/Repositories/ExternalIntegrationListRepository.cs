using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Data.Context;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using EDDY.IS.EmailMarketingIntegrator.Data.Mappers;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Repositories
{
    public class ExternalIntegrationListRepository : IExternalIntegrationListRepository
    {
        private readonly EMSContext _context;

        public ExternalIntegrationListRepository(EMSContext context)
        {
            _context = context;
        }

        public IEnumerable<Core.Entities.ExternalIntegrationList> GetExternalIntegrationLists(int externalIntegrationId)
        {
            var contextLists = (from l in _context.ExternalIntegrationList
                         where l.ExternalIntegrationId == externalIntegrationId && l.IsEnabled
                         select l).ToList();

            var mapper = new ExternalIntegrationListMapper();
            return mapper.Map(contextLists);
        }
    }
}

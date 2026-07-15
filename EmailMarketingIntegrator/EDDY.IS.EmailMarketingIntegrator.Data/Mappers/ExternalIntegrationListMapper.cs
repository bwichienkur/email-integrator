using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Mappers
{
    public class ExternalIntegrationListMapper
    {
        public IEnumerable<ExternalIntegrationList> Map(IEnumerable<Context.ExternalIntegrationList> contextLists)
        {
            var lists = new List<ExternalIntegrationList>();

            for (int i = 0; i < contextLists?.Count(); i++)
            {
                var contextList = contextLists.ElementAt(i);
                var list = new ExternalIntegrationList
                {
                    ExternalIntegrationId = contextList.ExternalIntegrationId,
                    ExternalListId = contextList.ExternalListId
                };
                lists.Add(list);
            }

            return lists;
        }
    }
}

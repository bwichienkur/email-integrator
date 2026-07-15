using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Data.Context;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Repositories
{
    public class CorrespondentRepository : ICorrespondentRepository
    {
        private readonly EMSContext _emsContext;

        public CorrespondentRepository(EMSContext emsContext)
        {
            _emsContext = emsContext;
        }

        public int CreateCorrespondent(Core.Entities.Correspondent correspondent)
        {
            var contextCorrespondent = new Context.Correspondent
            {
                ExternalIntegrationId = correspondent.ExternalIntegrationId,
                LeadId = correspondent.LeadId,
                ExternalCorrespondentId = correspondent.ExternalCorrespondentId
            };

            _emsContext.Correspondent.Add(contextCorrespondent);
            _emsContext.SaveChanges();

            return contextCorrespondent.CorrespondentId;
        }

        public void UpdateCorrespondentLead(int correspondentId, long newLeadId)
        {
            var c = _emsContext.Correspondent.FirstOrDefault(c => c.CorrespondentId == correspondentId);

            if (c != null)
            {
                c.LeadId = newLeadId;
                _emsContext.SaveChanges();
            }

            return;
        }

        public Core.Entities.Correspondent GetCorrespondent(int correspondentId)
        {
            Core.Entities.Correspondent correspondent = null;

            var contextCorrespondent = (from c in _emsContext.Correspondent
                                           where c.CorrespondentId == correspondentId
                                           select c).FirstOrDefault();

            if (contextCorrespondent != null)
            {
                correspondent = new Core.Entities.Correspondent
                {
                    CorrespondentId = contextCorrespondent.CorrespondentId,
                    ExternalCorrespondentId = contextCorrespondent.ExternalCorrespondentId,
                    ExternalIntegrationId = contextCorrespondent.ExternalIntegrationId,
                    LeadId = contextCorrespondent.LeadId
                };
            }

            return correspondent;
        }

        public Core.Entities.Correspondent GetCorrespondentByEMSLeadId(long emsLeadId)
        {
            Core.Entities.Correspondent correspondent = null;

            var contextCorrespondent = (from c in _emsContext.Correspondent
                                        where c.LeadId == emsLeadId
                                        select c).FirstOrDefault();

            if (contextCorrespondent != null)
            {
                correspondent = new Core.Entities.Correspondent
                {
                    CorrespondentId = contextCorrespondent.CorrespondentId,
                    ExternalCorrespondentId = contextCorrespondent.ExternalCorrespondentId,
                    ExternalIntegrationId = contextCorrespondent.ExternalIntegrationId,
                    LeadId = contextCorrespondent.LeadId
                };
            }

            return correspondent;
        }

        public Core.Entities.Correspondent GetCorrespondentByExternalCorrespondentId(int externalIntegrationId, int externalCorrespondentId)
        {
            Core.Entities.Correspondent correspondent = null;

            var contextCorrespondent = (from c in _emsContext.Correspondent
                                        where c.ExternalIntegrationId == externalIntegrationId && c.ExternalCorrespondentId == externalCorrespondentId
                                        select c).FirstOrDefault();

            if (contextCorrespondent != null)
            {
                correspondent = new Core.Entities.Correspondent
                {
                    CorrespondentId = contextCorrespondent.CorrespondentId,
                    ExternalCorrespondentId = contextCorrespondent.ExternalCorrespondentId,
                    ExternalIntegrationId = contextCorrespondent.ExternalIntegrationId,
                    LeadId = contextCorrespondent.LeadId
                };
            }

            return correspondent;
        }

    }
}

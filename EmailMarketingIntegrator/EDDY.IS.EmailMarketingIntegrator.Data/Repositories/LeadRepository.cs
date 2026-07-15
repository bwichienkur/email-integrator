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
    public class LeadRepository : ILeadRepository
    {
        private readonly EMSContext _context;

        public LeadRepository(EMSContext context)
        {
            _context = context;
        }

        public Core.Entities.Lead GetLeadByISLeadId(decimal isLeadId)
        {
            Context.Lead lead = (from l in _context.Lead
                                 where l.IsleadId == isLeadId
                                 select l).FirstOrDefault();

            return MapLead(lead);
        }

        public Core.Entities.Lead GetLeadByEMSLeadId(long emsLeadId)
        {
            Context.Lead lead = (from l in _context.Lead
                                 where l.LeadId == emsLeadId
                                 select l).FirstOrDefault();

            return MapLead(lead);
        }

        public Core.Entities.Correspondent GetLeadCorrespondentByInstitutionEmail(int institutionId, string email)
        {
            Core.Entities.Correspondent correspondent = null;
            
            var contextCorrespondent = (from l in _context.Lead
                                 join c in _context.Correspondent on l.LeadId equals c.LeadId
                                 where l.Email == email && l.InstitutionId == institutionId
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

        private Core.Entities.Lead MapLead(Context.Lead lead)
        {
            var leadMapper = new LeadMapper();
            return leadMapper.Map(lead);
        }

    }
}

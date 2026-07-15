using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Data.Context;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using EDDY.IS.EmailMarketingIntegrator.Data.Mappers.CustomFields;
using EDDY.IS.EmailMarketingIntegrator.Data.Mappers.CustomFieldMappers;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Repositories
{
    public class ActiveCampaignInstitututionCustomFieldsRepository : IActiveCampaignInstitututionCustomFieldsRepository
    {
        private readonly EMSContext _context;

        public ActiveCampaignInstitututionCustomFieldsRepository(EMSContext context)
        {
            _context = context;
        }

        public IActiveCampaignInstitutionCustomFields GetActiveCampaignInstitutionCustomFields(long leadId, int institutionId)
        {
            IActiveCampaignInstitutionCustomFields activeCampaignInstitutionCustomFields = null;

            if (institutionId == (int)Institutions.EvergladesUniversity)
            {
                var view = (from v in _context.VwEvergladesActiveCampaignCustomFieldValues
                            where v.LeadId == leadId
                            select v).FirstOrDefault();
                var mapper = new EvergladesCustomFieldMapper();
                activeCampaignInstitutionCustomFields = mapper.Map(view);
            }
            else if (institutionId == (int)Institutions.PostUniversity)
            {
                var view = (from v in _context.VwPostActiveCampaignCustomFieldValues
                            where v.LeadId == leadId
                            select v).FirstOrDefault();
                var mapper = new PostCustomFieldMapper();
                activeCampaignInstitutionCustomFields = mapper.Map(view);
            }
            else if (institutionId == (int)Institutions.CHCP)
            {
                var view = (from v in _context.VwCHCPActiveCampaignCustomFieldValues
                            where v.LeadID == leadId
                            select v).FirstOrDefault();
                var dupePhone = (from l in _context.VwCHCPActiveCampaignCustomFieldValues
                                 join c in _context.Correspondent on l.LeadID equals c.LeadId
                                 where l.Phone1 == view.Phone1 && l.LeadID != leadId
                                 select l).FirstOrDefault();
                bool isDupePhone = dupePhone != null ? true : false;
                var mapper = new CHCPCustomFieldMapper();
                activeCampaignInstitutionCustomFields = mapper.Map(view, isDupePhone);
            }


            return activeCampaignInstitutionCustomFields;
        }
    }
}

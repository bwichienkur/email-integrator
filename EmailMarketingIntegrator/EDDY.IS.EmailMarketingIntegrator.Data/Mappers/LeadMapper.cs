using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Mappers
{
    public class LeadMapper
    {
        public Core.Entities.Lead Map(Context.Lead lead)
        {
            Core.Entities.Lead leadEntity = null;

            if (lead is null)
                return leadEntity;

            leadEntity = new Core.Entities.Lead
            {
                LeadId = lead.LeadId,
                ISLeadId = lead.IsleadId ?? 0,
                FirstName = lead.FirstName,
                LastName = lead.LastName,
                Email = lead.Email,
                Phone1 = lead.Phone1,
                InstitutionId = lead.InstitutionId
            };

            return leadEntity;
        }
    }
}

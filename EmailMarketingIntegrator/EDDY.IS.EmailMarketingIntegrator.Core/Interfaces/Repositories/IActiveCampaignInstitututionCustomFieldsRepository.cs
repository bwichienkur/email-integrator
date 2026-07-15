using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories
{
    public interface IActiveCampaignInstitututionCustomFieldsRepository
    {
        IActiveCampaignInstitutionCustomFields GetActiveCampaignInstitutionCustomFields(long leadId, int institutionId);
    }
}

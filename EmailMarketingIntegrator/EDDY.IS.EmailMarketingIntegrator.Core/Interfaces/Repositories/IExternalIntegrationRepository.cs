using EDDY.IS.EmailMarketingIntegrator.Core.DTO;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories
{
    public interface IExternalIntegrationRepository
    {
        IExternalIntegration GetExternalIntegrationByInstitutionId(int institutionId);
        IExternalIntegration GetExternalIntegrationById(int externalIntegrationId);
        ExternalIntegrationLead GetExternalIntegrationLead(long emsLeadId);
        ExternalIntegrationLead GetExternalIntegrationLeadByISLeadId(decimal isLeadId);
    }
}

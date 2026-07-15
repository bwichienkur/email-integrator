using EDDY.IS.EmailMarketingIntegrator.Core.DTO;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Entities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services
{
    public interface IExternalIntegrationService
    {
        IExternalIntegration GetExternalIntegrationByInstitutionId(int institutionId);
        IExternalIntegration GetExternalIntegrationById(int externalIntegrationId);
        dynamic GetDynamicSPResult(string spName,int emsLeadId);
        ExternalIntegrationLead GetExternalIntegrationLead(long emsLeadId);
        ExternalIntegrationLead GetExternalIntegrationLeadByISLeadId(decimal isLeadId);
    }
}

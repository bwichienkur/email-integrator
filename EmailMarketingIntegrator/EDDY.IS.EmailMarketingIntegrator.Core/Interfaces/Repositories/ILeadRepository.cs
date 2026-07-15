using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories
{
    public interface ILeadRepository
    {
        Lead GetLeadByISLeadId(decimal isLeadId);
        Lead GetLeadByEMSLeadId(long emsLeadId);
        Correspondent GetLeadCorrespondentByInstitutionEmail(int institutionId, string email);
    }
}

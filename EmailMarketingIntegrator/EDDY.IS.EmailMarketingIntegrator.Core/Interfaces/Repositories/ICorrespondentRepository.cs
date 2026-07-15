using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories
{
    public interface ICorrespondentRepository
    {
        int CreateCorrespondent(Correspondent correspondent);
        Correspondent GetCorrespondent(int correspondentId);
        Correspondent GetCorrespondentByEMSLeadId(long emsLeadId);
        Correspondent GetCorrespondentByExternalCorrespondentId(int externalIntegrationId, int externalCorrespondentId);
        void UpdateCorrespondentLead(int correspondentId, long newLeadId);
    }
}

using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services
{
    public interface IInternalCorrespondentRetrievalService
    {
        Correspondent GetCorrespondent(int correspondentId);
        Correspondent GetCorrespondentByEMSLeadId(long emsLeadId);
        Correspondent GetCorrespondentByExternalCorrespondentId(int externalIntegrationId, int externalCorrespondentId);

    }
}

using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services
{
    public interface IInternalCorrespondentService
    {
        bool UpdateCorrespondentLead(int correspondentId, long newLeadId);
        int CreateCorrespondent(Correspondent c);
    }
}

using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services
{
    public interface IExternalCorrespondentService
    {

        bool UpdateEMSExternalCorrespondent(EMSLeadEvent e);
        bool CreateEMSExternalCorrespondent(EMSLeadEvent e);
        bool UpsertExternalCorrespondent(LeadDeliveredUpsertEvent e);

    }
}

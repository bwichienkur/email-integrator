using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services
{
    public interface ISubscriptionService
    {
        bool SubscribeToList(ListSubscriptionStagedEvent listSubscriptionStagedEvent);
        bool UnsubscribeByEMSLeadId(UnsubscribeByEMSLeadIdEvent unsubscribeByEMSLeadId);
    }
}

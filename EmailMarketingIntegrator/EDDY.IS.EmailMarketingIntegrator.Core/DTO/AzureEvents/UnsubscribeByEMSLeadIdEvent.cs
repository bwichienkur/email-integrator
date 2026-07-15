using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents
{
    public class UnsubscribeByEMSLeadIdEvent : BaseEvent
    {
        public UnsubscribeByEMSLeadIdEventData Data { get; set; }
    }

    public class UnsubscribeByEMSLeadIdEventData
    {
        public long EMSLeadId { get; set; }
    }

}

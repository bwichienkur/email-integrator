using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents
{
    public class LeadDeliveredUpsertEvent : BaseEvent
    {
        public LeadDeliveredUpsertEventData Data { get; set; }
    }

    public class LeadDeliveredUpsertEventData
    {
        public decimal ISLeadId { get; set; }
    }
}

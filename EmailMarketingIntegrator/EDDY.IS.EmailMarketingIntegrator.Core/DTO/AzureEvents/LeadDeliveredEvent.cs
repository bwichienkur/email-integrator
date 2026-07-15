using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents
{
    public class LeadDeliveredEvent : BaseEvent
    {
        public LeadDeliveredEventData Data { get; set; }
    }

    public class LeadDeliveredEventData
    {
        public decimal ISLeadId { get; set; }
    }
}

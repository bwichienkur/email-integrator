using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents
{
    public class ListSubscriptionStagedEvent : BaseEvent
    {
        public ListSubscriptionStagedEventData Data { get; set; }
    }

    public class ListSubscriptionStagedEventData
    {
        public int CorrespondentId { get; set; }
        public int ListId { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents
{
    public class SubscribedToListEvent : BaseEvent
    {
        public SubscribedToListEventData Data { get; set; }
    }

    public class SubscribedToListEventData
    {
        public int CorrespondentId { get; set; }
    }
}

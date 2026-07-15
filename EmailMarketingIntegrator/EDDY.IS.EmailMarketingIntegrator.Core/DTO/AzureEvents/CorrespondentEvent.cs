using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents
{
    public class CorrespondentEvent : BaseEvent
    {
        public CorrespondentEventData Data { get; set; }
    }

    public class CorrespondentEventData
    {
        public int CorrespondentId { get; set; }
    }
}

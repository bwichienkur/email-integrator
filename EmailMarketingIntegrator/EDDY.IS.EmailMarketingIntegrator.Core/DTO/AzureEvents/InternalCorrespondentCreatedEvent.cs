using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents
{
    public class InternalCorrespondentCreatedEvent : BaseEvent
    {
        public InternalCorrespondentCreatedEventData Data { get; set; }
    }

    public class InternalCorrespondentCreatedEventData
    {
        public int CorrespondentId { get; set; }
    }
}

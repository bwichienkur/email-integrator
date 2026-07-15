using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents
{
    public class ISLeadEvent : BaseEvent
    {
        public ISLeadEventData Data { get; set; }
    }

    public class ISLeadEventData
    {
        public decimal ISLeadId { get; set; }
    }

}

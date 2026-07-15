using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents
{
    public class EMSLeadEvent
    {
        public EMSLeadEventData Data { get; set; }
    }
    public class EMSLeadEventData
    {
        public long EMSLeadId { get; set; }
    }
}

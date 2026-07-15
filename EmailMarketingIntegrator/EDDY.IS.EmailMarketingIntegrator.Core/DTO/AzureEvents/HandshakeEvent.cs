using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents
{
    public class HandshakeEvent : BaseEvent
    {
        public HandshakeEventData Data { get; set; }
    }
    public class HandshakeEventData
    {
        public string ValidationCode { get; set; }
        public string ValidationUrl { get; set; }
    }
}

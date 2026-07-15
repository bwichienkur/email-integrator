using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents
{
    public class GenericEvent : BaseEvent
    {
        public object Data { get; set; }
    }
}

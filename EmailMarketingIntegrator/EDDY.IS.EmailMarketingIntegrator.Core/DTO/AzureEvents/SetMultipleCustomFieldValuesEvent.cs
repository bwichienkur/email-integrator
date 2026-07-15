using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents
{
    public class SetMultipleCustomFieldValuesEvent : BaseEvent
    {
        public SetMultipleCustomFieldValuesEventData Data { get; set; }
    }

    public class SetMultipleCustomFieldValuesEventData
    {
        public int ExternalIntegrationId { get; set; }
        public int EMSLeadId { get; set; }
        public ActionType ActionType { get; set; }
    }
}

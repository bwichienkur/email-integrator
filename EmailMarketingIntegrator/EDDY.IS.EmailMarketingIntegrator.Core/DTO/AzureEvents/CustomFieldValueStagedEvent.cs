using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents
{
    public class CustomFieldValueStagedEvent : BaseEvent
    {
        public CustomFieldValueStagedEventData Data { get; set; }
    }

    public class CustomFieldValueStagedEventData
    {
        public int ExternalIntegrationId { get; set; }
        public int ExternalCorrespondentId { get; set; }
        public string FieldId { get; set; }
        public string Value { get; set; }
    }
}

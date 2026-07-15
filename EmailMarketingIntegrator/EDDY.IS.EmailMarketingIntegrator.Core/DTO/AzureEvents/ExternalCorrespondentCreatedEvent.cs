using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents
{
    public class ExternalCorrespondentCreatedEvent : BaseEvent
    {
        public ExternalCorrespondentCreatedEventData Data { get; set; }
    }

    public class ExternalCorrespondentCreatedEventData
    {
        public int ExternalCorrespondentId { get; set; }
        public long LeadId { get; set; }
        public int ExternalIntegrationId { get; set; }
    }
}

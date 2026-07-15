using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents
{
    public class EMSExternalCorrespondentCreatedEvent
    {
        public EMSExternalCorrespondentCreatedEventData Data { get; set; }
    }
    public class EMSExternalCorrespondentCreatedEventData
    {
        public int ExternalCorrespondentId { get; set; }
        public long LeadId { get; set; }
        public int ExternalIntegrationId { get; set; }
    }
}

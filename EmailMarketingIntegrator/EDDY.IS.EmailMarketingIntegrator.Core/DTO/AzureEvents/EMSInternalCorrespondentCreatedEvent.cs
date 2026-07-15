using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents
{
    public class EMSInternalCorrespondentCreatedEvent
    {
        public EMSInternalCorrespondentCreatedEventData Data { get; set; }
    }
    public class EMSInternalCorrespondentCreatedEventData
    {
        public int CorrespondentId { get; set; }
        public int ExternalIntegrationId { get; set; }
        public long EMSLeadId { get; set; }
        public ActionType ActionType { get; set; }
    }
}

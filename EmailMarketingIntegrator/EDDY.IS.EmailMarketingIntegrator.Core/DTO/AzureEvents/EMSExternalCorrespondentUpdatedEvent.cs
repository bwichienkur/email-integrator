using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents
{
    public class EMSExternalCorrespondentUpdatedEvent
    {
        public EMSExternalCorrespondentUpdatedEventData Data { get; set; }
    }
    public class EMSExternalCorrespondentUpdatedEventData
    {
        public long EMSLeadId { get; set; }
        public int ExternalIntegrationId { get; set; }
        public ActionType ActionType { get; set; }
    }
}

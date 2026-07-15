using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.DTO
{
    public class CorrespondentCreateEvent
    {
        public string Topic { get; set; }
        public string Subject { get; set; }
        public string Id { get; set; }
        public string EventType { get; set; }
        public string EventTime { get; set; }
        public CorrespondentCreateEventData Data { get; set; }
        public string DataVersion { get; set; }
        public string MetadataVersion { get; set; }
    }

    public class CorrespondentCreateEventData
    {
        public long LeadId { get; set; }
    }

}

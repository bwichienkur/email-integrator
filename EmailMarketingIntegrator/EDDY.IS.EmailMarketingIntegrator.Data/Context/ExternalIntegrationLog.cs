using System;
using System.Collections.Generic;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Context
{
    public partial class ExternalIntegrationLog
    {
        public int LogId { get; set; }
        public string LogCategory { get; set; }
        public string Message { get; set; }
        public string Request { get; set; }
        public string Response { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.DTO.Requests
{
    public class ExternalWebServiceRequest
    {
        public string URL { get; set; }
        public string Content { get; set; }
        public KeyValuePair<string, string> AuthorizationHeader { get; set; }
    }
}

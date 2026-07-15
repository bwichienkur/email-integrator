using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.DTO.Responses
{
    public class ExternalWebServiceResponse
    {
        public string Content { get; set; }
        public int StatusCode { get; set; }
        public bool IsSuccessStatusCode { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Exceptions
{
    public class ExternalIntegrationNotFoundException : Exception
    {
        public ExternalIntegrationNotFoundException(string message) : base(message)
        {
        }
    }
}

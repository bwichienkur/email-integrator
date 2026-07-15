using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Exceptions
{
    public class FailedWebRequestException : Exception
    {
        public FailedWebRequestException(string message) : base(message)
        {
        }
    }
}

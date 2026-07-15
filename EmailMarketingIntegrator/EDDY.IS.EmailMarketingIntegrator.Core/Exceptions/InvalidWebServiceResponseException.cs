using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Exceptions
{
    public class InvalidWebServiceResponseException : Exception
    {
        public InvalidWebServiceResponseException()
        {
        }
        public InvalidWebServiceResponseException(string message) : base(message)
        {
        }
    }
}

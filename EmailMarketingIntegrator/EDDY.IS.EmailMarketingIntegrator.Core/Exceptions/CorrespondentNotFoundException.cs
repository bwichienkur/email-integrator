using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Exceptions
{
    public class CorrespondentNotFoundException : Exception
    {
        public CorrespondentNotFoundException(string message) : base(message)
        {
        }
    }
}

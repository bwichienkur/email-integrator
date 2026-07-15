using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Exceptions
{
    public class LeadNotFoundException : Exception
    {
        public LeadNotFoundException(string message) : base(message)
        {
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services
{
    public interface ILoggingService
    {
        void LogMessage(string logCategory, string message);

        void LogMessage(string logCategory, string message, object request, object response);
    }
}

using Newtonsoft.Json.Bson;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories
{
    public interface ILoggingRepository
    {
        void LogMessageAsync(string logCategory, string message);
        void LogMessageAsync(string logCategory, string message, string request, string response);
    }
}

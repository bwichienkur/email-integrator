using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Data.Context;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Repositories
{
    public class LoggingRepository : ILoggingRepository
    {
        private readonly EMSContext _emsContext;

        public LoggingRepository(EMSContext emsContext)
        {
            _emsContext = emsContext;
        }

        public void LogMessageAsync(string logCategory, string message)
        {
            var log = new Context.ExternalIntegrationLog
            {
                LogCategory = logCategory,
                Message = message,
                CreatedDate = DateTime.Now
            };

            SaveLogAsync(log);
        }

        public void LogMessageAsync(string logCategory, string message, string request, string response)
        {
            var log = new Context.ExternalIntegrationLog
            {
                LogCategory = logCategory,
                Message = message,
                Request = request,
                Response = response,
                CreatedDate = DateTime.Now
            };

            SaveLogAsync(log);
        }

        private void SaveLogAsync(Context.ExternalIntegrationLog externalIntegrationLog)
        {
            _emsContext.ExternalIntegrationLog.Add(externalIntegrationLog);
            _emsContext.SaveChanges();
        }
    }
}

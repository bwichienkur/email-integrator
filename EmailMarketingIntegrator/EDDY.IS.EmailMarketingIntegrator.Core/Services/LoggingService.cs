using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services
{
    public class LoggingService : ILoggingService
    {
        private readonly ILoggingRepository _loggingRepository;

        public LoggingService(ILoggingRepository loggingRepository)
        {
            _loggingRepository = loggingRepository;
        }

        public void LogMessage(string logCategory, string message)
        {
            if (string.IsNullOrWhiteSpace(logCategory) || string.IsNullOrWhiteSpace(message))
                return;

            _loggingRepository.LogMessageAsync(logCategory, message);
        }

        public void LogMessage(string logCategory, string message, object request, object response)
        {
            if (string.IsNullOrWhiteSpace(logCategory) || string.IsNullOrWhiteSpace(message))
                return;

            string requestJson = request is null ? null : JsonConvert.SerializeObject(request);
            string responseJson = response is null ? null : JsonConvert.SerializeObject(response);

            _loggingRepository.LogMessageAsync(logCategory, message, requestJson, responseJson);
        }
    }
}

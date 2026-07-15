using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services
{
    public class ExternalIntegrationListService : IExternalIntegrationListService
    {
        private readonly IExternalIntegrationListRepository _listRepository;
        private readonly ILoggingService _loggingService;

        public ExternalIntegrationListService(IExternalIntegrationListRepository listRepository, ILoggingService loggingService)
        {
            _listRepository = listRepository;
            _loggingService = loggingService;
        }

        public IEnumerable<ExternalIntegrationList> GetExternalIntegrationLists(int externalIntegrationId)
        {
            if (externalIntegrationId <= 0)
                throw new ArgumentException("Invalid ExternalIntegrationId Passed.");

            IEnumerable<ExternalIntegrationList> lists = _listRepository.GetExternalIntegrationLists(externalIntegrationId) ?? new List<ExternalIntegrationList>();

            if (lists.Count() < 1)
                _loggingService.LogMessage(LogCategory.Warning, $"No lists found for ExternalIntegrationId: {externalIntegrationId}");

            return lists;
        }
    }
}

using EDDY.IS.EmailMarketingIntegrator.Core.DTO;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services
{
    public class ActiveCampaignExternalIntegrationService : IExternalIntegrationService
    {
        private readonly IExternalIntegrationRepository _externalIntegrationRepository;
        private readonly IGenericRepository _genericRepository;
        private readonly ILoggingService _loggingService;

        public ActiveCampaignExternalIntegrationService(IExternalIntegrationRepository externalIntegrationRepository, ILoggingService loggingService, IGenericRepository genericRepository)
        {
            _externalIntegrationRepository = externalIntegrationRepository;
            _loggingService = loggingService;
            _genericRepository = genericRepository;
        }

        public IExternalIntegration GetExternalIntegrationByInstitutionId(int institutionId)
        {
            if (institutionId <= 0)
                throw new ArgumentException("Invalid InstitutionId Passed.", nameof(institutionId));

            IExternalIntegration externalIntegration = _externalIntegrationRepository.GetExternalIntegrationByInstitutionId(institutionId);

            if (externalIntegration is null)
                LogExternalIntegrationNotFound(nameof(institutionId), institutionId.ToString());

            return externalIntegration;
        }

        public IExternalIntegration GetExternalIntegrationById(int externalIntegrationId)
        {
            if (externalIntegrationId <= 0)
                throw new ArgumentException("Invalid ExternalIntegrationId Passed.", nameof(externalIntegrationId));

            IExternalIntegration externalIntegration = _externalIntegrationRepository.GetExternalIntegrationById(externalIntegrationId);

            if (externalIntegration is null)
                LogExternalIntegrationNotFound(nameof(externalIntegrationId), externalIntegrationId.ToString());

            return externalIntegration;
        }

        public dynamic GetDynamicSPResult(string spName, int emsLeadId)
        {
            if (emsLeadId <= 0)
                throw new ArgumentException("Invalid EMSLeadId Passed.", nameof(emsLeadId));

            if (string.IsNullOrEmpty(spName))
                throw new ArgumentException("No Stored Procedure name provided", nameof(spName));

            dynamic result = _genericRepository.GetDynamicSPResult(spName, emsLeadId);

            if (result is null)
                LogNoCustomFields(nameof(spName), emsLeadId.ToString());

            return result;
        }

        public ExternalIntegrationLead GetExternalIntegrationLead(long emsLeadId)
        {
            ExternalIntegrationLead result = null;

            if (emsLeadId <= 0)
                throw new ArgumentException("Invalid EMSLeadId Passed.", nameof(emsLeadId));

            result = _externalIntegrationRepository.GetExternalIntegrationLead(emsLeadId);

            return result;
        }

        public ExternalIntegrationLead GetExternalIntegrationLeadByISLeadId(decimal isLeadId)
        {
            ExternalIntegrationLead result = null;

            if (isLeadId <= 0)
                throw new ArgumentException("Invalid ISLeadId Passed.", nameof(isLeadId));

            result = _externalIntegrationRepository.GetExternalIntegrationLeadByISLeadId(isLeadId);

            return result;
        }


        private void LogExternalIntegrationNotFound(string key, string value)
        {
            _loggingService.LogMessage(LogCategory.Warning, $"ActiveCampaign ExternalIntegration Not Found, {key}: {value}");
        }

        private void LogNoCustomFields(string key, string value)
        {
            _loggingService.LogMessage(LogCategory.Warning, $"ActiveCampaign Custom Fields Not Returned, {key}: {value}");
        }

        
    }
}

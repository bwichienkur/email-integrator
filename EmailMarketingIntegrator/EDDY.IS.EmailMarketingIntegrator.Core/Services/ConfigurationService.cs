using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services
{
    public class ConfigurationService : IConfigurationService
    {
        private readonly IConfiguration _configuration;
        public ConfigurationService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string ActiveCampaignAPIUrl => _configuration[AppSettingKeys.ActiveCampaignBaseAPIUrl];

        public string EMSEventGridDomainUrl => _configuration[AppSettingKeys.EMSEventGridDomainUrl];

        public string EMSEventGridDomainAuthKey => _configuration[AppSettingKeys.EMSEventGridDomainAuthKey];

        public string EMSEventGridDomainAuthToken => _configuration[AppSettingKeys.EMSEventGridDomainAuthToken];
        public bool VerboseLogging => bool.Parse(_configuration[AppSettingKeys.VerboseLogging]);
    }
}

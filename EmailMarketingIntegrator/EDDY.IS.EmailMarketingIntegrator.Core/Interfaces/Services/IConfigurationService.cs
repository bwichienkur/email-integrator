using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services
{
    public interface IConfigurationService
    {
        string ActiveCampaignAPIUrl { get; }
        string EMSEventGridDomainUrl { get; }
        string EMSEventGridDomainAuthKey { get; }
        string EMSEventGridDomainAuthToken { get; }
        bool VerboseLogging { get; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Entities
{
    public interface IExternalIntegration
    {
        public int ExternalIntegrationId { get; set; }
        public int InstitutionId { get; set; }
        public string CreateSPName { get; set; }
        public string UpdateSPName { get; set; }
    }
}

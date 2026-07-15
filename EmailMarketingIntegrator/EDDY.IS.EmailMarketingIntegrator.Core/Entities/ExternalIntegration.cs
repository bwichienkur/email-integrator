using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Entities
{
    public abstract class ExternalIntegration : IExternalIntegration
    {
        public int ExternalIntegrationId { get; set; }
        public int InstitutionId { get; set; }
        public string CreateSPName { get; set; }
        public string UpdateSPName { get; set; }
        public bool SendEmptyValues { get; set; }
    }
}

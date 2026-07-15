using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.DTO
{
    public class CustomFieldValuesMapperInput
    {
        public int InstitutionId { get; set; }
        public string ContactId { get; set; }
        public IEnumerable<ActiveCampaignCustomField> CustomFields;
        public IActiveCampaignInstitutionCustomFields InstitutionCustomFields;
        public IDictionary<string, object> DynamicCustomFields;
        public bool SendEmptyValues { get; set; }
    }
}

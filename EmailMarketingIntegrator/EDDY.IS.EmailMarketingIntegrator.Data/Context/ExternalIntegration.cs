using System;
using System.Collections.Generic;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Context
{
    public partial class ExternalIntegration
    {
        public ExternalIntegration()
        {
            Correspondent = new HashSet<Correspondent>();
        }

        public int ExternalIntegrationId { get; set; }
        public int InstitutionId { get; set; }
        public bool IsEnabled { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string CreateSPName { get; set; }
        public string UpdateSPName { get; set; }
        public bool SendEmptyValues { get; set; }


        public virtual ICollection<Correspondent> Correspondent { get; set; }
    }
}

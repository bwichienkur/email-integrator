using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Entities
{
    public class ActiveCampaignContactWithCustomFields
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public List<ActiveCampaignCustomFieldValue> FieldValues { get; set; }
    }
}

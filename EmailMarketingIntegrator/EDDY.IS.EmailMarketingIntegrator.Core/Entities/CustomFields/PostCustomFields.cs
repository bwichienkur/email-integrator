using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Entities.CustomFields
{
    public class PostCustomFields : IActiveCampaignInstitutionCustomFields
    {
        public string Program { get; set; }
        public string currentlyhighschool { get; set; }
        public string MobilePhone { get; set; }
        public string Zip { get; set; }
        public string parentfname { get; set; }
        public string parentlname { get; set; }
        public string parentEmail { get; set; }
        public string parentPhone { get; set; }
    }
}

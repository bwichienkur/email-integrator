using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Enums
{
    public class EventGridTopics
    {
        public static string CorrespondentTopic => "externalemailcorrespondent";
        public static string ListTopic => "externalemaillist";
        public static string CustomFieldValueTopic => "activecampaigncustomfieldvalue";
        public static string EmailMarketingIntegratorTopic => "emailmarketingintegrator";
    }
}

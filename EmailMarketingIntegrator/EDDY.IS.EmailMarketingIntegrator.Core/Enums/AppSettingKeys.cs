using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Enums
{
    public class AppSettingKeys
    {
        public static string EMSConnectionString => "EMSConnection";
        public static string NexusConnectionString => "NexusConnection";
        public static string EddyLoggingConnectionString => "EddyLoggingConnection";
        public static string ActiveCampaignBaseAPIUrl => "ActiveCampaignBaseAPIUrl";
        public static string EMSEventGridDomainUrl => "EMSEventGridDomainUrl";
        public static string EMSEventGridDomainAuthKey => "EMSEventGridDomainAuthKey";
        public static string EMSEventGridDomainAuthToken => "EMSEventGridDomainAuthToken";
        public static string VerboseLogging => "VerboseLogging";
    }
}

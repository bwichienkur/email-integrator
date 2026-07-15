using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EDDY.IS.EmailMarketingIntegrator.API
{
    public class AppSettingKeys
    {
        public static string Environment => "Environment";
        public static string EMSConnectionString => "EMSConnection";
        public static string NexusConnectionString => "NexusConnection";
        public static string EddyLoggingConnectionString => "EddyLoggingConnection";
        public static string ActiveCampaignBaseAPIUrl => "ActiveCampaignBaseAPIUrl";
    }
}

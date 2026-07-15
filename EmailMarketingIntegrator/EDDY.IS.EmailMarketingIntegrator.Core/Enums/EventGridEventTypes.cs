using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Enums
{
    public class EventGridEventTypes
    {
        public static string CorrespondentCreated => "CorrespondentCreated";
        public static string ListSubscriptionStaged => "ListSubscriptionStaged";
        public static string SubscribedToList => "SubscribedToList";
        public static string CustomFieldValueStaged => "CustomFieldValueStaged";
        public static string ExternalCorrespondentCreated => "ExternalCorrespondentCreated";
        public static string InternalCorrespondentCreated => "InternalCorrespondentCreated";
        public static string EMSExternalCorrespondentCreated => "EMSExternalCorrespondentCreated";
        public static string EMSExternalCorrespondentUpdated => "EMSExternalCorrespondentUpdated";
        public static string EMSInternalCorrespondentCreated => "EMSInternalCorrespondentCreated";

    }
}

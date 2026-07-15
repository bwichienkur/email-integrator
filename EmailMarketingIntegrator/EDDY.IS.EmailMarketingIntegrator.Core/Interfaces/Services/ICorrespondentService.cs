using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.Responses;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services
{
    public interface ICorrespondentService
    {
        bool CreateCorrespondent(ISLeadEvent correspondentCreateEvent);
        bool StageCorrespondentSubscriptions(CorrespondentEvent correspondentEvent);
        bool AddCorrespondentToList(ListSubscriptionStagedEvent addToListEvent);
        bool StageCorrespondentCustomFieldValues(SubscribedToListEvent subscribedToListEvent);
        bool SetCorrespondentCustomFieldValue(CustomFieldValueStagedEvent setCustomFieldValueEvent);
    }
}

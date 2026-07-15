using EDDY.IS.EmailMarketingIntegrator.Core.DTO;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services
{
    public interface IActiveCampaignService
    {
        int CreateContact(Lead lead, out bool subscribeExistingLead);
        int UpdateContact(Lead lead, string correspondentId);
        bool AddContactToList(int externalIntegrationId, int externalCorrespondentId, int listId);
        IEnumerable<ActiveCampaignCustomFieldValue> GetCustomFieldValues(Correspondent correspondent);
        bool SetCustomFieldValue(int externalIntegrationId, ActiveCampaignCustomFieldValue customFieldValue);
        int CreateEMSContact(ExternalIntegrationLead lead);
        int UpdateEMSContact(ExternalIntegrationLead lead);
        bool SetMultipleCustomFieldValues(ExternalIntegrationLead lead, IDictionary<string, object> customFieldValue);
        bool IsDuplicateEmail(ExternalIntegrationLead lead, out int existingContactId);
        bool RemoveContactFromList(int externalIntegrationId, int externalCorrespondentId, IEnumerable<ExternalIntegrationList> lists);
    }
}

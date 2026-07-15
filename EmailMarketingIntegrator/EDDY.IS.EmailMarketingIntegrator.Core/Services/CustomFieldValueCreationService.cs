using EDDY.IS.EmailMarketingIntegrator.Core.DTO;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services
{
    public class CustomFieldValueCreationService : ICustomFieldValueCreationService
    {
        private readonly IActiveCampaignService _activeCampaignService;
        private readonly ILoggingService _loggingService;
        private readonly IEventGridService _eventGridService;
        private readonly IExternalIntegrationService _externalIntegrationService;
        private readonly ILeadService _leadService;

        public CustomFieldValueCreationService(IActiveCampaignService activeCampaignService, ILoggingService loggingService, IEventGridService eventGridService, IExternalIntegrationService externalIntegrationService, ILeadService leadService)
        {
            _activeCampaignService = activeCampaignService;
            _loggingService = loggingService;
            _eventGridService = eventGridService;
            _externalIntegrationService = externalIntegrationService;
            _leadService = leadService;
        }

        public bool SetCustomFieldValue(CustomFieldValueStagedEvent customFieldValueStagedEvent)
        {
            if (customFieldValueStagedEvent?.Data is null)
            {
                string eventJson = JsonConvert.SerializeObject(customFieldValueStagedEvent);
                throw new ArgumentNullException(nameof(customFieldValueStagedEvent), $"Event or Event Data is null, Event: {eventJson}");
            }

            var customFieldValue = new ActiveCampaignCustomFieldValue
            {
                Contact = customFieldValueStagedEvent.Data.ExternalCorrespondentId.ToString(),
                Field = customFieldValueStagedEvent.Data.FieldId,
                Value = customFieldValueStagedEvent.Data.Value
            };

            bool successful = _activeCampaignService.SetCustomFieldValue(customFieldValueStagedEvent.Data.ExternalIntegrationId, customFieldValue);

            return successful;
        }

        public bool SetMultipleCustomFieldValues(SetMultipleCustomFieldValuesEvent smcfv)
        {
            bool successful = true;

            if (smcfv?.Data is null)
            {
                string eventJson = JsonConvert.SerializeObject(smcfv);
                throw new ArgumentNullException(nameof(smcfv), $"Event or Event Data is null, Event: {eventJson}");
            }

            ExternalIntegrationLead lead = _externalIntegrationService.GetExternalIntegrationLead(smcfv.Data.EMSLeadId);

            string spName = string.Empty;

            if (smcfv.Data.ActionType == ActionType.Create)
                spName = lead.CreateSPName;
            else if (smcfv.Data.ActionType == ActionType.Update)
                spName = lead.UpdateSPName;

            //if there is no spname then we we don't need to add any custom fields
            if (!string.IsNullOrEmpty(spName))
            {
                //Get the custom fields based on the create sp
                IDictionary<string, object> customFields = GetCustomFields(smcfv.Data.EMSLeadId, smcfv.Data.ExternalIntegrationId, spName);
                successful = _activeCampaignService.SetMultipleCustomFieldValues(lead, customFields);
            }

            return successful;
        }

        private IDictionary<string, object> GetCustomFields(int emsLeadId, int externalIntegrationId, string spName)
        {
            IDictionary<string, object> result = new Dictionary<string, object>();

            if (string.IsNullOrEmpty(spName))
                return result;

            var spResult = _externalIntegrationService.GetDynamicSPResult(spName, emsLeadId);

            if (spResult != null)
            {
                result = (ExpandoObject)spResult as IDictionary<string, object>;
            }

            return result;
        }


    }
}

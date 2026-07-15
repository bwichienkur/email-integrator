using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Mappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Mappers
{
    public abstract class BaseCustomFieldValuesMapper : ICustomFieldValuesMapper
    {
        protected readonly string _contactId;
        protected readonly IEnumerable<ActiveCampaignCustomField> _customFields;

        protected Dictionary<string, string> _customFieldsMap;
        protected List<ActiveCampaignCustomFieldValue> _customFieldValues;

        public BaseCustomFieldValuesMapper(string contactId, IEnumerable<ActiveCampaignCustomField> customFields)
        {
            _contactId = contactId;
            _customFields = customFields;

            BuildCustomFieldMap();
        }

        public abstract IEnumerable<ActiveCampaignCustomFieldValue> Map();

        private void BuildCustomFieldMap()
        {
            _customFieldsMap = new Dictionary<string, string>();

            int length = _customFields?.Count() ?? 0;
            for (int i = 0; i < length; i++)
            {
                ActiveCampaignCustomField customField = _customFields.ElementAt(i);
                _customFieldsMap.TryAdd(customField.Title.Trim(), customField.Id);
            }
        }

        protected void AddActiveCampaignCustomFieldValue(string key, string value)
        {
            _customFieldsMap.TryGetValue(key, out string fieldId);

            if (!string.IsNullOrWhiteSpace(fieldId))
            {
                _customFieldValues.Add(new ActiveCampaignCustomFieldValue { Contact = _contactId, Field = fieldId, Value = value });
            }
        }
    }
}

using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities.CustomFields;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Mappers
{
    public class DynamicCustomFieldValuesMapper : BaseCustomFieldValuesMapper
    {
        private readonly IDictionary<string, object> _dynamicCustomFields;
        private readonly bool _sendEmptyValues;

        public DynamicCustomFieldValuesMapper(string contactId, IEnumerable<ActiveCampaignCustomField> customFields, IDictionary<string, object> dynamicCustomFields, bool sendEmptyValues)
            : base(contactId, customFields)
        {
            _dynamicCustomFields = dynamicCustomFields;
            _sendEmptyValues = sendEmptyValues;
        }

        public override IEnumerable<ActiveCampaignCustomFieldValue> Map()
        {
            _customFieldValues = new List<ActiveCampaignCustomFieldValue>();

            if (_dynamicCustomFields is null)
                return _customFieldValues;

            //loop through the dictionary and try to match to the names of the fields in active campaign
            foreach (var cf in _dynamicCustomFields)
            {
                if (_sendEmptyValues)
                {
                    AddActiveCampaignCustomFieldValue(cf.Key, cf.Value?.ToString() ?? string.Empty);
                }
                else
                {
                    if (cf.Value?.ToString() != string.Empty)
                    {
                        AddActiveCampaignCustomFieldValue(cf.Key, cf.Value?.ToString() ?? string.Empty);
                    }
                }
            }

            return _customFieldValues;
        }
    }
}

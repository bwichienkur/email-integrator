using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities.CustomFields;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Mappers
{
    public class CHCPCustomFieldValuesMapper :BaseCustomFieldValuesMapper
    {
        private readonly CHCPCustomFields _institutionCustomFields;

        public CHCPCustomFieldValuesMapper(string contactId, IEnumerable<ActiveCampaignCustomField> customFields, CHCPCustomFields institutionCustomFields)
            : base(contactId, customFields)
        {
            _institutionCustomFields = institutionCustomFields;
        }

        public override IEnumerable<ActiveCampaignCustomFieldValue> Map()
        {
            _customFieldValues = new List<ActiveCampaignCustomFieldValue>();

            if (_institutionCustomFields is null)
                return _customFieldValues;

            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.CreateDate), _institutionCustomFields.CreateDate);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.LeadID), _institutionCustomFields.LeadID);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.ISLeadID), _institutionCustomFields.ISLeadID);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.ZipCode), _institutionCustomFields.ZipCode);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.State), _institutionCustomFields.State);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.Program), _institutionCustomFields.Program);
            AddActiveCampaignCustomFieldValue("Degree Type", _institutionCustomFields.DegreeType);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.Campus), _institutionCustomFields.Campus);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.Modality), _institutionCustomFields.Modality);
            AddActiveCampaignCustomFieldValue("Lead Source", _institutionCustomFields.LeadSource);
            AddActiveCampaignCustomFieldValue("Duplicate Phone Number", _institutionCustomFields.DupePhoneNumber);

            return _customFieldValues;
        }
    }
}

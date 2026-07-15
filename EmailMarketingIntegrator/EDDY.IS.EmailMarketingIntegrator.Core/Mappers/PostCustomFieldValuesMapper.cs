using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities.CustomFields;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Mappers
{
    public class PostCustomFieldValuesMapper : BaseCustomFieldValuesMapper
    {
        private readonly PostCustomFields _institutionCustomFields;

        public PostCustomFieldValuesMapper(string contactId, IEnumerable<ActiveCampaignCustomField> customFields, PostCustomFields institutionCustomFields)
            : base(contactId, customFields)
        {
            _institutionCustomFields = institutionCustomFields;
        }

        public override IEnumerable<ActiveCampaignCustomFieldValue> Map()
        {
            _customFieldValues = new List<ActiveCampaignCustomFieldValue>();

            if (_institutionCustomFields is null)
                return _customFieldValues;

            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.Program), _institutionCustomFields.Program);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.currentlyhighschool), _institutionCustomFields.currentlyhighschool);
            AddActiveCampaignCustomFieldValue("Mobile Phone", _institutionCustomFields.MobilePhone);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.parentEmail), _institutionCustomFields.parentEmail);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.parentPhone), _institutionCustomFields.parentPhone);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.parentfname), _institutionCustomFields.parentfname);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.parentlname), _institutionCustomFields.parentlname);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.Zip), _institutionCustomFields.Zip);

            return _customFieldValues;
        }
    }
}

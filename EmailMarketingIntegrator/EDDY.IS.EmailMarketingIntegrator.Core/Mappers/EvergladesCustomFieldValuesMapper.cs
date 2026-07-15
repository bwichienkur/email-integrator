using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities.CustomFields;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Mappers
{
    public class EvergladesCustomFieldValuesMapper : BaseCustomFieldValuesMapper
    {
        private readonly EvergladesCustomFields _institutionCustomFields;

        public EvergladesCustomFieldValuesMapper(string contactId, IEnumerable<ActiveCampaignCustomField> customFields, EvergladesCustomFields institutionCustomFields)
            : base(contactId, customFields)
        {
            _institutionCustomFields = institutionCustomFields;
        }

        public override IEnumerable<ActiveCampaignCustomFieldValue> Map()
        {
            _customFieldValues = new List<ActiveCampaignCustomFieldValue>();

            if (_institutionCustomFields is null)
                return _customFieldValues;

            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.LeadID), _institutionCustomFields.LeadID);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.Organization), _institutionCustomFields.Organization);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.LocationID), _institutionCustomFields.LocationID);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.Location), _institutionCustomFields.Location);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.LeadState), _institutionCustomFields.LeadState);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.LeadStatus), _institutionCustomFields.LeadStatus);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.DayPhone), _institutionCustomFields.DayPhone);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.Address1), _institutionCustomFields.Address1);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.City), _institutionCustomFields.City);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.State), _institutionCustomFields.State);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.ZipCode), _institutionCustomFields.ZipCode);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.Country), _institutionCustomFields.Country);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.Program), _institutionCustomFields.Program);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.IsTest), _institutionCustomFields.IsTest);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.GradYear), _institutionCustomFields.GradYear);
            AddActiveCampaignCustomFieldValue(nameof(_institutionCustomFields.DateCreated), _institutionCustomFields.DateCreated);

            return _customFieldValues;
        }
    }
}

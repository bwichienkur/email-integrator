using EDDY.IS.EmailMarketingIntegrator.Core.Entities.CustomFields;
using EDDY.IS.EmailMarketingIntegrator.Data.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Mappers.CustomFieldMappers
{
    public class CHCPCustomFieldMapper
    {
        public CHCPCustomFields Map(VwCHCPActiveCampaignCustomFieldValues customFieldView, bool isDupePhone)
        {
            CHCPCustomFields chcpCustomFields = null;

            if (customFieldView != null)
            {
                chcpCustomFields = new CHCPCustomFields
                {
                    CreateDate = customFieldView.CreateDate.ToString("MM/dd/yyyy h:mm tt"),
                    LeadID = customFieldView.LeadID.ToString(),
                    ISLeadID = customFieldView.ISLeadID.ToString(),
                    ZipCode = customFieldView.ZipCode,
                    State = customFieldView.State,
                    Program = customFieldView.Program,
                    DegreeType = customFieldView.DegreeType,
                    Campus = customFieldView.Campus,
                    Modality = customFieldView.Modality,
                    LeadSource = customFieldView.LeadSource,
                    DupePhoneNumber = isDupePhone ? "Yes" : string.Empty
                };
            }

            return chcpCustomFields;
        }
    }
}

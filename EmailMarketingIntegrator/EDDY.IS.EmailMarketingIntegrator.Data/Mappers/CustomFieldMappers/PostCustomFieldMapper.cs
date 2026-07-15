using EDDY.IS.EmailMarketingIntegrator.Core.Entities.CustomFields;
using EDDY.IS.EmailMarketingIntegrator.Data.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Mappers.CustomFieldMappers
{
    public class PostCustomFieldMapper
    {
        public PostCustomFields Map(VwPostActiveCampaignCustomFieldValues customFieldView)
        {
            PostCustomFields postCustomFields = null;

            if (customFieldView != null)
            {
                postCustomFields = new PostCustomFields
                {
                    Program = customFieldView.Program,
                    currentlyhighschool = customFieldView.currentlyhighschool,
                    MobilePhone = customFieldView.MobilePhone,
                    parentEmail = customFieldView.parentEmail,
                    parentPhone = customFieldView.parentPhone,
                    parentfname = customFieldView.parentfname,
                    parentlname = customFieldView.parentlname,
                    Zip = customFieldView.Zip
                };
            }

            return postCustomFields;
        }
    }
}

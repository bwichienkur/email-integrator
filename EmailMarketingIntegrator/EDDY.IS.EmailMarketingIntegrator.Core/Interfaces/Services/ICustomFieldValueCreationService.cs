using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services
{
    public interface ICustomFieldValueCreationService
    {
        bool SetCustomFieldValue(CustomFieldValueStagedEvent customFieldValueStagedEvent);
        bool SetMultipleCustomFieldValues(SetMultipleCustomFieldValuesEvent smcfvEvent);
    }
}

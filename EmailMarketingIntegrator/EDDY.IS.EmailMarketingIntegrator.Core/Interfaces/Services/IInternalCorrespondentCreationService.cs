using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services
{
    public interface IInternalCorrespondentCreationService
    {
        bool CreateInternalCorrespondent(ExternalCorrespondentCreatedEvent externalCorrespondentCreatedEvent);
        bool CreateEMSInternalCorrespondent(EMSExternalCorrespondentCreatedEvent externalCorrespondentCreatedEvent);
    }
}

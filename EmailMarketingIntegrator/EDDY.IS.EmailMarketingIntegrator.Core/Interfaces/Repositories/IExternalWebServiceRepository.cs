using EDDY.IS.EmailMarketingIntegrator.Core.DTO.Requests;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.Responses;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories
{
    public interface IExternalWebServiceRepository
    {
        Task<ExternalWebServiceResponse> PostAsync(ExternalWebServiceRequest request);
        Task<ExternalWebServiceResponse> GetAsync(ExternalWebServiceRequest request);
        Task<ExternalWebServiceResponse> PutAsync(ExternalWebServiceRequest request);
    }
}

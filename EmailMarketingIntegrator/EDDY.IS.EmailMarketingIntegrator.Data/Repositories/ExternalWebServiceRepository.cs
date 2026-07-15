using EDDY.IS.EmailMarketingIntegrator.Core.DTO.Requests;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.Responses;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Repositories
{
    public class ExternalWebServiceRepository : IExternalWebServiceRepository
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ExternalWebServiceRepository(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<ExternalWebServiceResponse> PostAsync(ExternalWebServiceRequest request)
        {
            ExternalWebServiceResponse result;

            var content = new StringContent(request.Content);
            HttpClient client = GetHttpClient(request);
            HttpResponseMessage response = await client.PostAsync(request.URL, content);
            result = await MapResponseAsync(response);

            return result;
        }

        public async Task<ExternalWebServiceResponse> PutAsync(ExternalWebServiceRequest request)
        {
            ExternalWebServiceResponse result;

            var content = new StringContent(request.Content);
            HttpClient client = GetHttpClient(request);
            HttpResponseMessage response = await client.PutAsync(request.URL, content);
            result = await MapResponseAsync(response);

            return result;
        }

        public async Task<ExternalWebServiceResponse> GetAsync(ExternalWebServiceRequest request)
        {
            ExternalWebServiceResponse result;

            HttpClient client = GetHttpClient(request);
            HttpResponseMessage response = await client.GetAsync(request.URL);
            result = await MapResponseAsync(response);

            return result;
        }

        private HttpClient GetHttpClient(ExternalWebServiceRequest request)
        {
            HttpClient client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Add(request.AuthorizationHeader.Key, request.AuthorizationHeader.Value);
            return client;
        }

        private async Task<ExternalWebServiceResponse> MapResponseAsync(HttpResponseMessage response)
        {
            return new ExternalWebServiceResponse
            {
                Content = await response.Content.ReadAsStringAsync(),
                StatusCode = (int)response.StatusCode,
                IsSuccessStatusCode = response.IsSuccessStatusCode
            };
        }
    }
}

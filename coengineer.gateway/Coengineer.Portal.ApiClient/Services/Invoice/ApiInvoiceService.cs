using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiInvoiceService : ApiClientBase, IApiInvoiceService
    {
        public ApiInvoiceService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig) 
            : base(apiConfig.AdministrationUrl, 
                ApiConstants.ApiRouteInvoices, 
                httpClient, 
                serviceProvider)
        {
        }

        public async Task<Response<List<InvoiceSummaryDto>>> GetInvoicesAsync(
            InvoicesCriteriaDto criteria)
        {
            try
            {
                var apiEndpoint = $"/{ ApiRoute }{criteria.ToQueryParameter()}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<InvoiceSummaryDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<InvoiceSummaryDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<InvoiceSummaryDto>(exception.Message);
            }
        }

        public async Task<Response<InvoiceDto>> GetInvoiceAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ ApiRoute }/{id}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiEntityResponseAsync<InvoiceDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<InvoiceDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> CreateInvoiceAsync(InvoiceCreateDto payload)
        {
            try
            {
                return await CreateEntityAsync<IdResponseDto, InvoiceCreateDto>(
                    payload, ApiRequester.Admin);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        
        public async Task<Response<IdResponseDto>> UpdateInvoiceAsync(
            Guid id,
            InvoiceUpdateDto payload)
        {
            try
            {
                return await UpdateEntityAsync<IdResponseDto, InvoiceUpdateDto>(
                    id, payload, ApiRequester.Admin);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }
    }
}

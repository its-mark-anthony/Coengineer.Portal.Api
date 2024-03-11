using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

using Coengineer.Portal.Core.Properties;

using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiDeliveryService : ApiClientBase, IApiDeliveryService
    {
        public ApiDeliveryService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig) 
            : base(apiConfig.AdministrationUrl, 
                ApiConstants.ApiRouteDeliveries, 
                httpClient, 
                serviceProvider)
        {
        }

        public async Task<Response<List<DeliveryDto>>> GetDeliveriesAsync(DeliveryCriteriaDto criteria)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}{criteria.ToQueryParameter()}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiCollectionResponseAsync<DeliveryDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<DeliveryDto>(exception.Message);
            }
        }

        public async Task<Response<DeliveryDto>> GetDeliveryAsync(Guid id)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, id));

                return await MapApiEntityResponseAsync<DeliveryDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<DeliveryDto>(exception.Message);
            }

        }

        public async Task<Response<IdResponseDto>> PatchDeliveryAsync(
             Guid id,
             DeliveryPatchDto payload)
        {
            try
            {
                return await PatchEntityAsync<IdResponseDto, DeliveryPatchDto>(
                    id, payload, ApiRequester.Admin);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> CreateDeliveryAsync(DeliveryCreateDto payload)
        {
            try
            {
                return await CreateEntityAsync<IdResponseDto, DeliveryCreateDto>(payload);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception, $"Error on creating new vendor.");
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }
    }
}

using System;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    /// <summary>
    /// Api Client Factory Based has the common implementation on all the operations 
    /// similar to CRUD operations. @Note: Only inherit to this class once your entity has common operation.
    /// </summary>
    /// <typeparam name="TEntityDto">Entity DTO Model</typeparam>
    /// <typeparam name="TEntityDetailsDto">Entity Details DTO Model</typeparam>
    /// <typeparam name="TCreateDto">Entity Create DTO Model</typeparam>
    /// <typeparam name="TUpdateDto">Entity Update DTO Model</typeparam>
    /// <typeparam name="TCriteria">Entity Criteria Search Model</typeparam>
    public abstract class ApiClientFactoryBase<TEntityDto, TEntityDetailsDto, TCreateDto, TUpdateDto, TCriteria> :
        ApiClientBase,
        IApiClientFactoryBase<TEntityDto, TEntityDetailsDto, TCreateDto, TUpdateDto, TCriteria>
        where TCriteria : ISearchCriteria
    {
        protected readonly ILogger<ApiClientFactoryBase<TEntityDto, TEntityDetailsDto, TCreateDto, TUpdateDto, TCriteria>> logger;

        public ApiClientFactoryBase(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            ILogger<ApiClientFactoryBase<TEntityDto, TEntityDetailsDto, TCreateDto, TUpdateDto, TCriteria>> logger,
            string baseUrl,
            string baseRoute)
            : base(httpClient, httpClientOptions, baseUrl, baseRoute)
        {
            this.logger = logger;
        }

        /// <summary>
        /// Searches all the entities based on DB Request payload
        /// </summary>
        /// <param name="request">Request payload to be obtained in the database</param>
        public virtual async Task<ServiceCollectionResponse<TEntityDto>> SearchEntitiesAsync(
            TCriteria request,
            Paging paging,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/search";
                var apiResponse = await ApiHttpClient(requester)
                    .PostAsync(paging.ToParameterString(apiEndpoint),
                    SerializeRequestPayload(request));
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, ApiRoute));
                }
                return await MapApiCollectionResponseAsync<TEntityDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TEntityDto>(exception.Message);
            }
        }

        /// <summary>
        /// Gets the entity based on the given id
        /// </summary>
        /// <param name="id">Id of the entity to be obtained</param>
        public virtual async Task<ServiceEntityResponse<TEntityDetailsDto>> GetEntityAsync(
            Guid id,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}";
                var apiResponse = await ApiHttpClient(requester).GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, ApiRoute, id));
                }
                return await MapApiEntityResponseAsync<TEntityDetailsDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TEntityDetailsDto>(exception.Message);
            }
        }

        /// <summary>
        /// Creates the entity based on payload
        /// </summary>
        /// <param name="payload">Payload of the entity to be created</param>
        public virtual async Task<ServiceEntityResponse<TEntityDetailsDto>> CreateEntityAsync(
            TCreateDto payload,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}";
                var apiResponse = await ApiHttpClient(requester)
                    .PostAsync(apiEndpoint, SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(
                        Resource.GetString(CoreResource.CreateEntityError, apiEndpoint));
                }
                return await MapApiEntityResponseAsync<TEntityDetailsDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TEntityDetailsDto>(exception.Message);
            }
        }

        /// <summary>
        /// Updates the entity based on payload
        /// </summary>
        /// <param name="id">Id of the entity to be updated</param>
        /// <param name="payload">Target payload to be set</param>
        public virtual async Task<ServiceEntityResponse<TEntityDetailsDto>> UpdateEntityAsync(
            Guid id,
            TUpdateDto payload,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}";
                var apiResponse = await ApiHttpClient(requester)
                    .PutAsync(apiEndpoint, SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.UpdateEntityError, ApiRoute, id));
                }
                return await MapApiEntityResponseAsync<TEntityDetailsDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TEntityDetailsDto>(exception.Message);
            }
        }

        /// <summary>
        /// Deletes entity based on id provided
        /// </summary>
        /// <param name="id">Id of the entity to be deleted</param>
        public virtual async Task<ServiceEntityResponse<TEntityDetailsDto>> DeleteEntityAsync(
            Guid id,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}";
                var apiResponse = await ApiHttpClient(requester).DeleteAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.DeleteEntityError, ApiRoute, id));
                }
                return await MapApiEntityResponseAsync<TEntityDetailsDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TEntityDetailsDto>(exception.Message);
            }
        }
    }
}

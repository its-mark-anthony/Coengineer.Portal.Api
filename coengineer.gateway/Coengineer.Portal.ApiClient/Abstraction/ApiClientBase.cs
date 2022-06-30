using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public abstract class ApiClientBase : IApiClientBase
    {
        private readonly HttpClient _apiHttpClient;
        private readonly IHttpClientOptions _httpClientOptions;

        protected string ApiRoute { get; }
        protected ILogger<ApiClientBase> Logger { get; }
        protected IMapper Mapper { get; }
        protected IUserContext UserContext { get; }
        protected IServiceProvider ServiceProvider { get; }

        public ApiClientBase(
            string baseUrl,
            string baseRoute,
            HttpClient httpClient,
            IServiceProvider serviceProvider)
        {
            ApiRoute = baseRoute;
            ServiceProvider = serviceProvider;

            _apiHttpClient = httpClient;
            _apiHttpClient.BaseAddress = new Uri(baseUrl);
            _apiHttpClient.Timeout = TimeSpan.FromMinutes(10);

            UserContext = serviceProvider.GetService(typeof(IUserContext)) as IUserContext;
            Mapper = serviceProvider.GetService(typeof(IMapper)) as IMapper;
            Logger = serviceProvider.GetService(typeof(ILogger<ApiClientBase>)) as ILogger<ApiClientBase>;
            _httpClientOptions = serviceProvider.GetService(typeof(IHttpClientOptions)) as IHttpClientOptions;
        }

        //public ApiClientBase(
        //    HttpClient httpClient, 
        //    IHttpClientOptions httpClientOptions, 
        //    string baseUrl, 
        //    string baseRoute,
        //    IMapper mapper,
        //    ILogger<ApiClientBase> logger)
        //{
        //    _apiHttpClient = httpClient;
        //    _apiHttpClient.BaseAddress = new Uri(baseUrl);
        //    _apiHttpClient.Timeout = TimeSpan.FromMinutes(10);
        //    _httpClientOptions = httpClientOptions;

        //    ApiRoute = baseRoute;
        //    Mapper = mapper;
        //    Logger = logger;
        //    // TODO(apascual): Remove the logger and mapper to null when all the inherted classes has been updated
        //}

        /// <summary>
        /// Gets the API HTTP Clien instance
        /// </summary>
        public HttpClient ApiHttpClient(ApiRequester requester = ApiRequester.Secured)
        {
            // Reconfigure httpheaders to get the latest JWTToken from HttpClientOptions
            _apiHttpClient.DefaultRequestHeaders.Clear();
            _apiHttpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            _apiHttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(ApiConstants.HttpSchemeBearer, _httpClientOptions.JwtToken);
            _apiHttpClient.DefaultRequestHeaders.Add(ApiConstants.HttpHeaderUserId, _httpClientOptions.UserId.ToString());
            _apiHttpClient.DefaultRequestHeaders.Add(ApiConstants.HttpHeaderCompanyId, _httpClientOptions.CompanyId.ToString());
            if (requester == ApiRequester.Admin)
                _apiHttpClient.DefaultRequestHeaders.Add(ApiConstants.HttpHeaderBypassSecurity, ApiRequester.Admin.ToString());
            return _apiHttpClient;
        }

        /// <summary>
        /// Serialized entity payload to its corresponding type
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be serialized</typeparam>
        /// <param name="entity">Entity to be serialized</param>
        protected HttpContent SerializeRequestPayload<TEntity>(TEntity entity)
        {
            if (Equals(entity, null)) return null;
            var myContent = entity.SerializeEntity();
            var buffer = Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            return byteContent;
        }

        /// <summary>
        /// Maps the API entity collection success response
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be mapped</typeparam>
        /// <param name="content">HTTP content to be mapped</param>
        protected async Task<Response<List<TEntity>>> MapApiCollectionResponseAsync<TEntity>(HttpContent content)
        {
            if (Equals(content, null)) return null;
            var contentJson = await content.ReadAsStringAsync();
            return contentJson.DeserializeEntity<Response<List<TEntity>>>();
        }

        /// <summary>
        /// Maps the API entity success response
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be mapped</typeparam>
        /// <param name="content">HTTP content to be mapped</param>
        protected async Task<Response<TEntity>> MapApiEntityResponseAsync<TEntity>(HttpContent content)
        {
            if (Equals(content, null)) return null;
            var contentJson = await content.ReadAsStringAsync();
            return contentJson.DeserializeEntity<Response<TEntity>>();
        }

        /// <summary>
        /// Maps the API error entity collection response
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be mapped</typeparam>
        /// <param name="errorMessage">Error message to display</param>
        protected Response<List<TEntity>> MapApiErrorCollectionResponse<TEntity>(string errorMessage)
        {
            var error = new Error()
            {
                Code = ErrorCode.InternalServerError,
                Message = errorMessage
            };
            return Response<List<TEntity>>.InternalServerError(error);
        }

        /// <summary>
        /// Maps the API error entity response
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be mapped</typeparam>
        /// <param name="errorMessage">Error message to display</param>
        protected Response<TEntity> MapApiErrorEntityResponse<TEntity>(string errorMessage)
        {
            var error = new Error()
            {
                Code = ErrorCode.InternalServerError,
                Message = errorMessage
            };
            return Response<TEntity>.InternalServerError(error);
        }

        /// <summary>
        /// Maps the API unprocessable entity response
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be mapped</typeparam>
        /// <param name="errorMessage">Error message to display</param>
        protected Response<TEntity> MapApiUnprocessableEntityResponse<TEntity>(string errorMessage)
        {
            var error = new Error()
            {
                Code = ErrorCode.UnprocessableEntity,
                Message = errorMessage
            };
            return Response<TEntity>.UnprocessableEntityError(error);
        }

        /// <summary>
        /// Maps the API unprocessable collection response
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be mapped</typeparam>
        /// <param name="errorMessage">Error message to display</param>
        protected Response<List<TEntity>> MapApiUnprocessableCollectionResponse<TEntity>(string errorMessage)
        {
            var error = new Error()
            {
                Code = ErrorCode.UnprocessableEntity,
                Message = errorMessage
            };
            return Response<List<TEntity>>.UnprocessableEntityError(error);
        }

        /// <summary>
        /// Creates the entity based on payload
        /// </summary>
        /// <param name="payload">Payload of the entity to be created</param>
        protected async Task<Response<TDetailsDto>> CreateEntityAsync<TDetailsDto, TCreateDto>(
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
                return await MapApiEntityResponseAsync<TDetailsDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                return MapApiErrorEntityResponse<TDetailsDto>(exception.Message);
            }
        }

        /// <summary>
        /// Updates the entity based on payload
        /// </summary>
        /// <param name="id">Id of the entity to be updated</param>
        /// <param name="payload">Target payload to be set</param>
        protected async Task<Response<TDetailsDto>> UpdateEntityAsync<TDetailsDto, TUpdateDto>(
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
                    throw new Exception(Resource.GetString(CoreResource.UpdateEntityError, id));
                }
                return await MapApiEntityResponseAsync<TDetailsDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                return MapApiErrorEntityResponse<TDetailsDto>(exception.Message);
            }
        }

        /// <summary>
        /// Patches the entity based on payload
        /// </summary>
        /// <param name="id">Id of the entity to be patched.</param>
        /// <param name="payload">Target patch payload to be set.</param>
        protected async Task<Response<TDetailsDto>> PatchEntityAsync<TDetailsDto, TPatchDto>(
            Guid id,
            TPatchDto payload,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}";
                var apiResponse = await ApiHttpClient(requester)
                    .PatchAsync(apiEndpoint, SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.PatchEntityError, id));
                }
                return await MapApiEntityResponseAsync<TDetailsDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                return MapApiErrorEntityResponse<TDetailsDto>(exception.Message);
            }
        }

        /// <summary>
        /// Deletes entity based on id provided
        /// </summary>
        /// <param name="id">Id of the entity to be deleted</param>
        protected async Task<Response<TDetailsDto>> DeleteEntityAsync<TDetailsDto>(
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
                return await MapApiEntityResponseAsync<TDetailsDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                return MapApiErrorEntityResponse<TDetailsDto>(exception.Message);
            }
        } 
    }
}

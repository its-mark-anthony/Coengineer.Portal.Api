using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public abstract class ApiClientBase : IApiClientBase
    {
        private readonly HttpClient _apiHttpClient;
        private readonly IHttpClientOptions _httpClientOptions;

        protected string ApiRoute { get; }

        public ApiClientBase(HttpClient httpClient, IHttpClientOptions httpClientOptions, string baseUrl, string baseRoute)
        {
            _apiHttpClient = httpClient;
            _apiHttpClient.BaseAddress = new Uri(baseUrl);
            _httpClientOptions = httpClientOptions;
            ApiRoute = baseRoute;
        }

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
    }
}

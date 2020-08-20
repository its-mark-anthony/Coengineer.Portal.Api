using System;
using System.Collections.Generic;
using System.Linq;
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
        /// Maps the API entity collection success response
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be mapped</typeparam>
        /// <param name="content">HTTP content to be mapped</param>
        protected async Task<ServiceCollectionResponse<TEntity>> MapApiCollectionResponseAsync<TEntity>(HttpContent content)
        {
            if (Equals(content, null)) return null;
            var contentJson = await content.ReadAsStringAsync();
            return contentJson.DeserializeEntity<ServiceCollectionResponse<TEntity>>();
        }

        /// <summary>
        /// Maps the API entity success response
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be mapped</typeparam>
        /// <param name="content">HTTP content to be mapped</param>
        protected async Task<ServiceEntityResponse<TEntity>> MapApiEntityResponseAsync<TEntity>(HttpContent content)
        {
            if (Equals(content, null)) return null;
            var contentJson = await content.ReadAsStringAsync();
            return contentJson.DeserializeEntity<ServiceEntityResponse<TEntity>>();
        }

        /// <summary>
        /// Maps the API error entity collection response
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be mapped</typeparam>
        /// <param name="errorMessage">Error message to display</param>
        protected ServiceCollectionResponse<TEntity> MapApiErrorCollectionResponse<TEntity>(string error)
        {
            return new ServiceCollectionResponse<TEntity>(
                new ErrorBase()
                {
                    Message = error,
                    Code = ErrorCode.InternalServerError
                });
        }

        /// <summary>
        /// Maps the API error entity collection response
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be mapped</typeparam>
        /// <param name="errors">Error to be mapped on the response</param>
        protected ServiceCollectionResponse<TEntity> MapApiErrorCollectionResponse<TEntity>(ErrorBase[] errors)
        {
            return new ServiceCollectionResponse<TEntity>(errors);
        }

        /// <summary>
        /// Maps the API error entity response
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be mapped</typeparam>
        /// <param name="errorMessage">Error message to display</param>
        protected ServiceEntityResponse<TEntity> MapApiErrorEntityResponse<TEntity>(string error)
        {
            return new ServiceEntityResponse<TEntity>(
                new ErrorBase()
                {
                    Message = error,
                    Code = ErrorCode.InternalServerError
                });
        }

        /// <summary>
        /// Maps the API error entity response
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be mapped</typeparam>
        /// <param name="errors">Error to be mapped on the response</param>
        protected ServiceEntityResponse<TEntity> MapApiErrorEntityResponse<TEntity>(ErrorBase[] errors)
        {
            return new ServiceEntityResponse<TEntity>(errors);
        }

        /// <summary>
        /// Maps the API unprocessable entity response
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be mapped</typeparam>
        /// <param name="errorMessage">Error message to display</param>
        protected ServiceEntityResponse<TEntity> MapApiUnprocessableEntityResponse<TEntity>(string errorMessage)
        {
            return new ServiceEntityResponse<TEntity>(
                ResponseStatusCode.UnprocessableEntity,
                new ErrorBase()
                {
                    Message = errorMessage,
                    Code = ErrorCode.UnprocessableEntity
                });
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
        /// Validates all the properties accross entity and throws UnProcessableException when failed
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be checked</typeparam>
        /// <param name="entity">Entity to be validated</param>
        protected void ValidateProperties<TEntity>(TEntity entity)
        {
            if (Equals(entity, null)) return;

            var validationResults = ValidateEntityProperties(entity);
            var hasValidationError = !Equals(validationResults, null) && validationResults.Any();
            if (hasValidationError)
            {
                throw new UnprocessableEntityException(validationResults.Select(item => item.ErrorMessage).ToList());
            }
        }

        /// <summary>
        /// Validates Entity Properties and return the validation results
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be checked</typeparam>
        /// <param name="entity">Entity to be validated</param>
        private IList<ApiValidationResult> ValidateEntityProperties<TEntity>(TEntity entity)
        {
            if (Equals(entity, null)) return null;

            var consolidatedValidationResults = new List<ApiValidationResult>();
            var entityProperties = entity.GetType().GetProperties();

            foreach (var propertyInfo in entityProperties)
            {
                // Recursion for object types properties
                var propertyObjectAttribute = propertyInfo.GetCustomAttribute(typeof(PropertyObjectAttribute));
                if (!Equals(propertyObjectAttribute, null))
                {
                    var propertyValue = propertyInfo.GetValue(entity);
                    var isPropertyArray = typeof(IEnumerable<object>).IsAssignableFrom(propertyInfo.PropertyType) ||
                        typeof(ICollection<object>).IsAssignableFrom(propertyInfo.PropertyType);
                    if (isPropertyArray)
                    {
                        var propertyValues = new List<object>(propertyValue as IEnumerable<object>);
                        propertyValues.ForEach(objectData =>
                        {
                            var objectValidationResults = ValidateEntityProperties(objectData);
                            if (!Equals(objectValidationResults, null))
                            {
                                consolidatedValidationResults.AddRange(objectValidationResults);
                            }
                        });
                    }
                    else
                    {
                        var objectValidationResults = ValidateEntityProperties(propertyValue);
                        if (!Equals(objectValidationResults, null))
                        {
                            consolidatedValidationResults.AddRange(objectValidationResults);
                        }
                    }
                    continue;
                }

                var validationResults = ApiValidationManager.InitializeFactories().ValidateProperty(entity, propertyInfo);
                consolidatedValidationResults.AddRange(validationResults);
            }
            return consolidatedValidationResults;
        }
    }
}

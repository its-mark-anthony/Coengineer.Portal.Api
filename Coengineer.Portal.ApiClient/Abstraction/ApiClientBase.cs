using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public abstract class ApiClientBase : IApiClientBase
    {
        public ApiClientBase(
            HttpClient httpClient,
            string baseUrl)
        {
            ApiHttpClient = httpClient;
            ApiHttpClient.BaseAddress = new Uri(baseUrl);

            ApiHttpClient.DefaultRequestHeaders.Accept.Clear();
            ApiHttpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public HttpClient ApiHttpClient { get; }

        protected async Task<ServiceCollectionResponse<TEntity>> MapApiCollectionResponseAsync<TEntity>(HttpContent content)
        {
            if (Equals(content, null)) return null;
            return await content.ReadAsAsync<ServiceCollectionResponse<TEntity>>();
        }

        protected async Task<ServiceEntityResponse<TEntity>> MapApiEntityResponseAsync<TEntity>(HttpContent content)
        {
            if (Equals(content, null)) return null;
            return await content.ReadAsAsync<ServiceEntityResponse<TEntity>>();
        }

        protected ServiceCollectionResponse<TEntity> MapApiErrorCollectionResponse<TEntity>(string error)
        {
            return new ServiceCollectionResponse<TEntity>(
                new ErrorBase()
                {
                    Message = error,
                    Code = ErrorCode.InternalServerError
                });
        }

        protected ServiceEntityResponse<TEntity> MapApiErrorEntityResponse<TEntity>(string error)
        {
            return new ServiceEntityResponse<TEntity>(
                new ErrorBase()
                {
                    Message = error,
                    Code = ErrorCode.InternalServerError
                });
        }
    }
}

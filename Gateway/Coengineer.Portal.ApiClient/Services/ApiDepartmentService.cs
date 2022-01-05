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
    public class ApiDepartmentService : ApiClientBase, IApiDepartmentService
    {
        public ApiDepartmentService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig) 
            : base(apiConfig.AdministrationUrl, 
                ApiConstants.ApiRouteDepartments,
                httpClient,
                serviceProvider)
        {
        }

        public async Task<Response<List<DepartmentDto>>> GetAllAsync(
            DepartmentsCriteriaDto criteria,
            ApiRequester requester)
        {
            try
            {
                var apiCriteria = Mapper.Map<DepartmentsCriteria>(criteria);
                var apiEndPoint = $"/{ ApiRoute }{ apiCriteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient(requester).GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiCollectionResponseAsync<DepartmentDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<DepartmentDto>(exception.Message);
            }
        }
    }
}

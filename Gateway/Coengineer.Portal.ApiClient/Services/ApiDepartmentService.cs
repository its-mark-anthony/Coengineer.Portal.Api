using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using AutoMapper;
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
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            IMapper mapper,
            ILogger<ApiDepartmentService> logger) :
                base(httpClient, httpClientOptions, apiConfig.AdministrationUrl, ApiConstants.ApiRouteDepartments, mapper, logger)
        {
        }

        public async Task<Response<List<DepartmentDto>>> SearchDepartmentsAsync(
            DepartmentsCriteriaDto criteria,
            ApiRequester requester)
        {
            try
            {
                var apiCriteria = Mapper.Map<DepartmentsCriteria>(criteria);
                var apiEndPoint = $"/{ ApiRoute }/search";
                var apiResponse = await ApiHttpClient(requester).PostAsync(apiEndPoint,
                    SerializeRequestPayload(apiCriteria));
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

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
    public class ApiEngineeringDbProjectService : ApiClientBase, IApiEngineeringDbProjectService
    {
        public ApiEngineeringDbProjectService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig) :
          base(apiConfig.EngineeringDbUrl,
              ApiConstants.ApiRouteEngineeringDbProjects, 
              httpClient,
              serviceProvider)
        { }

        public async Task<Response<List<EngineeringDbProjectDto>>> GetProjectsAsync(
            EngineeringDbProjectsCriteriaDto criteria)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}{ criteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var assetResponse = await MapApiEntityResponseAsync<List<EngineeringDbProjectDto>>(
                    apiResponse.Content);
                return assetResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<EngineeringDbProjectDto>>(exception.Message);
            }
        }

        public async Task<Response<EngineeringDbProjectDto>> GetProjectAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var assetResponse = await MapApiEntityResponseAsync<EngineeringDbProjectDto>(
                    apiResponse.Content);
                return assetResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<EngineeringDbProjectDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> CreateProjectAsync(EngineeringDbProjectCreateDto payload)
        {
            try
            {
                return await CreateEntityAsync<IdResponseDto, EngineeringDbProjectCreateDto>(
                    payload, ApiRequester.Admin);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> UpdateProjectAsync(
            Guid id, 
            EngineeringDbProjectUpdateDto payload)
        {
            try
            {
                return await UpdateEntityAsync<IdResponseDto, EngineeringDbProjectUpdateDto>(
                    id, payload, ApiRequester.Admin);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> PatchProjectAsync(
            Guid id,
            EngineeringDbProjectPatchDto payload)
        {
            try
            {
                return await PatchEntityAsync<IdResponseDto, EngineeringDbProjectPatchDto>(
                    id, payload, ApiRequester.Admin);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<bool>> DeleteProjectAsync(Guid id)
        {
            try
            {
                return await DeleteEntityAsync<bool>(id, ApiRequester.Admin);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<bool>(exception.Message);
            }
        }
    }
}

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
    public class ApiProjectBudgetService : ApiClientBase, IApiProjectBudgetService
    {
        public ApiProjectBudgetService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig)
            : base(apiConfig.AdministrationUrl,
                ApiConstants.ApiRouteProjects,
                httpClient,
                serviceProvider)
        {
        }

        public async Task<Response<List<ProjectBudgetDto>>> GetProjectBudgetsAsync(
            Guid projectId,
            ProjectBudgetCriteria criteria)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{projectId}/budgets/{ criteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndpoint));

                return await MapApiEntityResponseAsync<List<ProjectBudgetDto>>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ProjectBudgetDto>>(exception.Message);
            }
        }

        public async Task<Response<ProjectBudgetDto>> CreateProjectBudgetsAsync(
            Guid projectId,
            ProjectBudgetCreateDto payload)
        {
            try
            {
                var route = $"/{ApiRoute}/{projectId}/budgets";
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(route, SerializeRequestPayload(payload));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.CreateEntityError, route));

                return await MapApiEntityResponseAsync<ProjectBudgetDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectBudgetDto>(exception.Message);
            }
        }

        public async Task<Response<ProjectBudgetDto>> UpdateProjectBudgetsAsync(
            Guid id,
            ProjectBudgetUpdateDto payload)
        {
            try
            {
                var route = $"/{ApiRoute}/budgets/{id}";
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .PutAsync(route, SerializeRequestPayload(payload));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.UpdateEntityError, route));

                return await MapApiEntityResponseAsync<ProjectBudgetDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectBudgetDto>(exception.Message);
            }
        }

        public async Task<Response<ProjectBudgetDto>> DeleteProjectBudgetAsync(Guid id)
        {
            try
            {
                var route = $"/{ApiRoute}/budgets/{id}";
                var response = await ApiHttpClient(ApiRequester.Admin).DeleteAsync(route);
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.DeleteEntityError, route));

                return await MapApiEntityResponseAsync<ProjectBudgetDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectBudgetDto>(exception.Message);
            }
        }

        public async Task<Response<List<ProjectBudgetSummaryDto>>> GetProjectBudgetSummariesAsync(
            Guid projectId,
            ProjectBudgetCriteria criteria)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{projectId}/budget-summary/{ criteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndpoint));

                return await MapApiEntityResponseAsync<List<ProjectBudgetSummaryDto>>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ProjectBudgetSummaryDto>>(exception.Message);
            }
        }
    }
}

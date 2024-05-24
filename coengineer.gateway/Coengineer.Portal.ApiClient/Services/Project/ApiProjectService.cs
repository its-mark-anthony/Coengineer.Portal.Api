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
    public class ApiProjectService : ApiClientBase, IApiProjectService
    {
        public ApiProjectService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig)
            : base(apiConfig.AdministrationUrl,
                ApiConstants.ApiRouteProjects,
                httpClient,
                serviceProvider)
        { }

        public async Task<Response<List<ProjectDto>>> GetProjectsAsync(
            ProjectsCriteriaDto criteria,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                criteria.IsListingOnly = true;

                var apiEndPoint = $"/{ ApiRoute}{criteria.ToQueryParameter()}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiCollectionResponseAsync<ProjectDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ProjectDto>(exception.Message);
            }
        }

        public async Task<Response<List<ProjectDto>>> SearchProjectsAsync(ProjectsCriteriaDto criteria)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/search";
                var apiResponse = await ApiHttpClient().PostAsync(apiEndPoint, SerializeRequestPayload(criteria));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiCollectionResponseAsync<ProjectDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ProjectDto>(exception.Message);
            }
        }

        public async Task<Response<ProjectDetailsDto>> GetProjectAsync(
            Guid id,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}";
                var apiResponse = await ApiHttpClient(requester).GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, id));

                return await MapApiEntityResponseAsync<ProjectDetailsDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectDetailsDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> CloneProjectAsync(
            Guid id,
            ProjectCloneDto payload,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var response = await ApiHttpClient(requester)
                    .PostAsync($"/{ ApiRoute }/{ id }/clone", SerializeRequestPayload(payload));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, ApiRoute, id));

                return await MapApiEntityResponseAsync<IdResponseDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> CreateProjectAsync(
            ProjectCreateDto payload)
        {
            return await CreateEntityAsync<IdResponseDto, ProjectCreateDto>(payload, ApiRequester.Admin);
        }

        public async Task<Response<IdResponseDto>> UpdateProjectAsync(
            Guid id,
            ProjectUpdateDto payload)
        {
            return await UpdateEntityAsync<IdResponseDto, ProjectUpdateDto>(id, payload, ApiRequester.Admin);
        }

        public async Task<Response<IdResponseDto>> PatchProjectAsync(
            Guid id,
            ProjectPatchDto payload)
        {
            return await PatchEntityAsync<IdResponseDto, ProjectPatchDto>(id, payload, ApiRequester.Admin);
        }

        public async Task<Response<bool>> DeleteProjectAsync(
            Guid id)
        {
            return await DeleteEntityAsync<bool>(id, ApiRequester.Admin);
        }

        public async Task<Response<ProjectCashflowDto>> GetProjectCashflowAsync(ProjectCashflowCriteriaDto criteria)
        {
            try
            {
                var response = await ApiHttpClient().GetAsync($"/{ApiRoute}/cashflow{criteria.ToQueryParameter()}");
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, "project cashflow"));

                return await MapApiEntityResponseAsync<ProjectCashflowDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectCashflowDto>(exception.Message);
            }
        }

        public async Task<Response<List<ProjectUtilisationDto>>> GetProjectUtilisationAsync(ProjectUtilisationCriteriaDto criteria)
        {
            try
            {
                var response = await ApiHttpClient().GetAsync($"/{ApiRoute}/utilisation{criteria.ToQueryParameter()}");
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, "project utilisation"));

                return await MapApiCollectionResponseAsync<ProjectUtilisationDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ProjectUtilisationDto>(exception.Message);
            }
        }

        public async Task<Response<List<ProjectRevenueDto>>> GetProjectRevenueAsync(ProjectRevenueCriteriaDto criteria)
        {
            try
            {
                var response = await ApiHttpClient().GetAsync($"/{ApiRoute}/revenue{criteria.ToQueryParameter()}");
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, "project revenue"));

                return await MapApiCollectionResponseAsync<ProjectRevenueDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ProjectRevenueDto>(exception.Message);
            }
        }

        public async Task<Response<List<ProjectSummaryDto>>> GetProjectSummariesAsync(ProjectSummaryCriteriaDto criteria)
        {
            try
            {
                var response = await ApiHttpClient().GetAsync($"/{ApiRoute}/summaries{criteria.ToQueryParameter()}");
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, "project summary"));

                return await MapApiCollectionResponseAsync<ProjectSummaryDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ProjectSummaryDto>(exception.Message);
            }
        }

        public async Task<Response<ProjectSummaryDto>> GetProjectSummaryAsync(Guid id)
        {
            try
            {
                var response = await ApiHttpClient().GetAsync($"/{ApiRoute}/{id}/summary");
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, "project summary"));

                return await MapApiEntityResponseAsync<ProjectSummaryDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectSummaryDto>(exception.Message);
            }
        }

        public async Task<Response<ProjectInvoiceSummaryDto>> GetProjectInvoicesSummaryAsync(Guid id)
        {
            try
            {
                var response = await ApiHttpClient().GetAsync($"/{ApiRoute}/{id}/invoices/summary");
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, "Project Invoices Summary"));

                return await MapApiEntityResponseAsync<ProjectInvoiceSummaryDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectInvoiceSummaryDto>(exception.Message);
            }
        }

        public async Task<Response<List<ProjectIncomeSummaryDto>>> GetProjectIncomeSummaryAsync(
            Guid id,
            ProjectIncomeSummaryFilterDto filter)
        {
            try
            {
                var response = await ApiHttpClient().GetAsync($"/{ApiRoute}/{id}/income-summary{filter.ToQueryParameter()}");
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, "Project Income Summary"));

                return await MapApiCollectionResponseAsync<ProjectIncomeSummaryDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ProjectIncomeSummaryDto>(exception.Message);
            }
        }

        #region Project Client
        /// <inheritdoc/>
        public async Task<Response<ClientDto>> GetProjectClientDetailAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/clients/{id}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiEntityResponseAsync<ClientDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ClientDto>(exception.Message);
            }
        }
        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.BackgroundJob;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiProjectBudgetService : ApiClientBase, IApiProjectBudgetService
    {
        private readonly IBackgroundJobEventBus _backgroundJobService;
        private readonly IReportGenerateDirector _reportGenerateDirector;

        public ApiProjectBudgetService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig,

            IBackgroundJobEventBus backgroundJobService,
            IReportGenerateDirector reportGenerateDirector)
            : base(apiConfig.AdministrationUrl,
                ApiConstants.ApiRouteProjects,
                httpClient,
                serviceProvider)
        {
            _backgroundJobService = backgroundJobService;
            _reportGenerateDirector = reportGenerateDirector;
        }

        public async Task<Response<List<ProjectBudgetDto>>> GetProjectBudgetsAsync(
            Guid projectId,
            ProjectBudgetCriteriaDto criteria)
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

        public async Task<Response<IdResponseDto>> CreateProjectBudgetsAsync(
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

                return await MapApiEntityResponseAsync<IdResponseDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> UpdateProjectBudgetsAsync(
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

                return await MapApiEntityResponseAsync<IdResponseDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<bool>> DeleteProjectBudgetAsync(Guid id)
        {
            try
            {
                var route = $"/{ApiRoute}/budgets/{id}";
                var response = await ApiHttpClient(ApiRequester.Admin).DeleteAsync(route);
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.DeleteEntityError, route));

                return await MapApiEntityResponseAsync<bool>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<bool>(exception.Message);
            }
        }

        public async Task<Response<ProjectBudgetSummaryDto>> GetProjectBudgetSummaryAsync(Guid projectId)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{projectId}/budgets/summary";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndpoint));

                return await MapApiEntityResponseAsync<ProjectBudgetSummaryDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectBudgetSummaryDto>(exception.Message);
            }
        }

        public async Task<Response<JobSummaryDto>> ExportAsync(
            Guid projectId,
            ReportExportRequestDto payload)
        {
            try
            {
                var reportDetails = new ReportDetailsDto()
                {
                    EntityType = EntityType.Task,
                };
                var reportGenerateRequest = new ReportGenerateRequestDto()
                {
                    FilterRequest = payload.FilterRequest
                };

                var reportGenerate = ReportGenerateFactory
                    .InitializeFactories(ServiceProvider, reportDetails, reportGenerateRequest)
                    .GetReportGenerateFactory();

                var jobSummary = new JobSummaryDto()
                {
                    JobId = Guid.NewGuid(),
                    JobType = JobType.ReportAttachment,
                    ReferenceObject = payload.ReferenceObject
                };

                _reportGenerateDirector.SetReportGenerate(reportGenerate);

                var backgroundJobRequest = new ExportReportBackgroundJob()
                {
                    ReportId = Guid.NewGuid(),
                    FileType = payload.FileType,
                    JobSummary = jobSummary
                };
                _backgroundJobService.Publish(backgroundJobRequest);

                return Response<JobSummaryDto>.Success(jobSummary);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<JobSummaryDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> ImportDefaultAsync(
            Guid projectId,
            BudgetImportDefaultItemRequestDto payload)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{projectId}/budgets/import-default-items";
                var apiResponse = await ApiHttpClient().PostAsync(apiEndpoint, SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndpoint));

                return await MapApiEntityResponseAsync<IdResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }
    }
}

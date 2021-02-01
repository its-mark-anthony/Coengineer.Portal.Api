using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiProjectService : ApiClientFactoryBase<
        ProjectDto,
        ProjectDetailsDto,
        ProjectCreateDto,
        ProjectUpdateDto,
        ProjectsCriteria>, IApiProjectService
    {
        private readonly IApiCompanyService _apiCompanyService;
        private readonly IApiProjectManagerService _apiProjectManagerService;
        private readonly IApiTaskHoursService _apiTaskHoursService;

        public ApiProjectService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiProjectService> logger,
            IApiCompanyService apiCompanyService,
            IApiProjectManagerService apiProjectManagerService,
            IApiTaskHoursService apiTaskHoursService) :
          base(httpClient, httpClientOptions, logger, apiConfig.ProjectUrl, ApiConstants.ApiRouteProjects)
        {
            _apiCompanyService = apiCompanyService;
            _apiProjectManagerService = apiProjectManagerService;
            _apiTaskHoursService = apiTaskHoursService;
        }

        public override async Task<ServiceCollectionResponse<ProjectDto>> GetEntitiesAsync(
            DbRequest<ProjectsCriteria> request,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var baseResponse = await base.GetEntitiesAsync(request, requester);
                if (!baseResponse.IsSuccessful || baseResponse.Data.IsNullOrEmpty())
                    return baseResponse;

                var projectManagerIds = baseResponse.Data.Select(project => project.ProjectManagerId).Distinct();
                var projectManagerBuilder = new ExpressionQueryBuilder().AddOperator(ExpressionConstants.OrOperator);
                foreach (var projectManagerId in projectManagerIds)
                {
                    if (projectManagerId.HasValue)
                        projectManagerBuilder.SetProperty(nameof(ProjectManagerDto.Id), projectManagerId.Value);
                }

                var companyIds = baseResponse.Data.Select(project => project.CompanyId).Distinct();
                var companyBuilder = new ExpressionQueryBuilder().AddOperator(ExpressionConstants.OrOperator);
                foreach (var companyId in companyIds)
                {
                    if (companyId.HasValue)
                        companyBuilder.SetProperty(nameof(CompanyDto.Id), companyId.Value);
                }

                var companies = await _apiCompanyService.GetEntitiesAsync(
                    new DbRequest<CompaniesCriteria>(
                        companyBuilder.BuildExpressionQuery(), 
                        pageSize: ApiConstants.MaximumPageSize),
                    ApiRequester.Admin);

                var projectManagers = await _apiProjectManagerService.GetEntitiesAsync(
                    new DbRequest<ProjectManagersCriteria>(projectManagerBuilder.BuildExpressionQuery()),
                    ApiRequester.Admin);

                foreach (var project in baseResponse.Data)
                {
                    var companyData = companies.Data
                        .FirstOrDefault(company => company.Id == project.CompanyId);
                    if (companyData != null)
                        project.CompanyName = companyData.Name;

                    var projectManagerData = projectManagers.Data
                        .FirstOrDefault(projectManager => projectManager.Id == project.ProjectManagerId);
                    if (projectManagerData != null)
                        project.ProjectManagerName = projectManagerData.UserFullName;

                    if (request.Criteria.IncludeActualHours)
                        await UpdateActualHoursAsync(project.Tasks);
                }

                return baseResponse;
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ProjectDto>(exception.Message);
            }
        }

        public override async Task<ServiceEntityResponse<ProjectDetailsDto>> GetEntityAsync(
            Guid id,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var baseResponse = await base.GetEntityAsync(id, requester);
                if (!baseResponse.IsSuccessful || baseResponse.Data == null)
                    return baseResponse;

                if (baseResponse.Data.CompanyId.HasValue)
                {
                    var companyResponse = await _apiCompanyService.GetEntityAsync(
                        baseResponse.Data.CompanyId.Value,
                        ApiRequester.Admin);
                    if (companyResponse.IsSuccessful && companyResponse.Data != null)
                    {
                        baseResponse.Data.Company = companyResponse.Data;
                        baseResponse.Data.CompanyName = companyResponse.Data.Name;
                    }
                }

                if (baseResponse.Data.ProjectManagerId.HasValue)
                {
                    var projectManagerResponse = await _apiProjectManagerService.GetEntityAsync(
                        baseResponse.Data.ProjectManagerId.Value,
                        ApiRequester.Admin);
                    if (projectManagerResponse.IsSuccessful && projectManagerResponse.Data != null)
                    {
                        baseResponse.Data.ProjectManager = projectManagerResponse.Data;
                        baseResponse.Data.ProjectManagerName = projectManagerResponse.Data.UserFullName;
                    }
                }

                await UpdateActualHoursAsync(baseResponse.Data.Tasks);
                return baseResponse;
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectDetailsDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<ProjectDto>> CloneProjectAsync(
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

                return await MapApiEntityResponseAsync<ProjectDto>(response.Content);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<ProjectTaskDto>> GetAllTasksAsync(
            DbRequest<TasksCriteria> request)
        {
            try
            {
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .GetAsync(request.ToParameterQueryString($"/{ ApiRoute }/{ Guid.Empty }/tasks"));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError));

                var tasks = await MapApiCollectionResponseAsync<ProjectTaskDto>(apiResponse.Content);
                if (request.Criteria.IncludeActualHours)
                    await UpdateActualHoursAsync(tasks.Data);

                return tasks;
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ProjectTaskDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<ProjectTaskDto>> GetProjectTasksAsync(
            Guid id, 
            DbRequest<TasksCriteria> request)
        {
            try
            {
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .GetAsync(request.ToParameterQueryString($"/{ ApiRoute }/{ id }/tasks"));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError));

                var tasks = await MapApiCollectionResponseAsync<ProjectTaskDto>(response.Content);
                if (request.Criteria.IncludeActualHours)
                    await UpdateActualHoursAsync(tasks.Data);

                return tasks;
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ProjectTaskDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<ProjectTaskDto>> GetProjectTaskAsync(Guid id, Guid taskId)
        {
            try
            {
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .GetAsync($"/{ ApiRoute }/{ id }/tasks/{ taskId }");
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, ApiRoute, id));

                var task = await MapApiEntityResponseAsync<ProjectTaskDto>(response.Content);
                await UpdateActualHoursAsync(task.Data);

                return task;
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectTaskDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<ProjectTaskDto>> SaveProjectTasksAsync(
            Guid id,
            ProjectTaskSaveListDto tasksPayload)
        {
            try
            {
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync($"/{ ApiRoute }/{ id }/tasks", SerializeRequestPayload(tasksPayload));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, ApiRoute, id));

                return await MapApiCollectionResponseAsync<ProjectTaskDto>(response.Content);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ProjectTaskDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<ProjectTaskDto>> CreateProjectTaskAsync(
            Guid id,
            ProjectTaskCreateDto createPayload)
        {
            try
            {
                var route = $"/{ ApiRoute }/{ id }/tasks";
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(route, SerializeRequestPayload(createPayload));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.CreateEntityError, route));

                return await MapApiEntityResponseAsync<ProjectTaskDto>(response.Content);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectTaskDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<ProjectTaskDto>> UpdateProjectTaskAsync(
            Guid id,
            Guid taskId,
            ProjectTaskUpdateDto updatePayload)
        {
            try
            {
                var route = $"/{ ApiRoute }/{ id }/tasks/{ taskId }";
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .PutAsync(route, SerializeRequestPayload(updatePayload));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.UpdateEntityError, route));

                return await MapApiEntityResponseAsync<ProjectTaskDto>(response.Content);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectTaskDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<ProjectTaskDto>> DeleteProjectTaskAsync(Guid id, Guid taskId)
        {
            try
            {
                var route = $"/{ ApiRoute }/{ id }/tasks/{ taskId }";
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .DeleteAsync(route);
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.DeleteEntityError, route));

                return await MapApiEntityResponseAsync<ProjectTaskDto>(response.Content);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectTaskDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<ProjectDto>> SearchProject(ProjectsCriteria criteria)
        {
            try
            {
                var route = $"/{ ApiRoute }/search";
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(route, SerializeRequestPayload(criteria));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.CreateEntityError, route));

                return await MapApiCollectionResponseAsync<ProjectDto>(response.Content);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ProjectDto>(exception.Message);
            }
        }

        private async Task UpdateActualHoursAsync(ProjectTaskDto task)
        {
            var tasks = new[] { task };
            var allTasks = TaskUtility.GetAllTasks(tasks);
            var entriesCriteria = new DbRequest<TimesheetEntriesCriteria>(new TimesheetEntriesCriteria()
            {
                TaskIds = allTasks.Select(task => task.Id)
            });

            var taskActualHoursResponse = await _apiTaskHoursService.GetTaskActualHoursAsync(entriesCriteria);
            if (taskActualHoursResponse.IsSuccessful && !taskActualHoursResponse.Data.IsNullOrEmpty())
            {
                var taskActualHours = taskActualHoursResponse.Data;
                TaskUtility.UpdateTaskActualHours(tasks, taskActualHours);
            }
        }

        private async Task UpdateActualHoursAsync(IEnumerable<ProjectTaskDto> tasks)
        {
            var allTasks = TaskUtility.GetAllTasks(tasks);
            var entriesCriteria = new DbRequest<TimesheetEntriesCriteria>(new TimesheetEntriesCriteria()
            {
                TaskIds = allTasks.Select(task => task.Id)
            });

            var taskActualHoursResponse = await _apiTaskHoursService.GetTaskActualHoursAsync(entriesCriteria);
            if (taskActualHoursResponse.IsSuccessful && !taskActualHoursResponse.Data.IsNullOrEmpty())
            {
                var taskActualHours = taskActualHoursResponse.Data;
                TaskUtility.UpdateTaskActualHours(tasks, taskActualHours);
            }
        }
    }
}

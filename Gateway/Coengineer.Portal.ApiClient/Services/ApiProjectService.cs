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
    public class ApiProjectService : ApiClientBase, IApiProjectService
    {
        private readonly IApiCompanyService _apiCompanyService;
        private readonly IApiProjectManagerService _apiProjectManagerService;
        private readonly IApiTaskHoursService _apiTaskHoursService;
        private readonly IApiProjectClientEngagementService _apiProjectClientEngagementService;

        public ApiProjectService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig,

            IApiCompanyService apiCompanyService,
            IApiProjectManagerService apiProjectManagerService,
            IApiTaskHoursService apiTaskHoursService,
            IApiProjectClientEngagementService apiProjectClientEngagementService)
            : base(apiConfig.ProjectUrl, 
                ApiConstants.ApiRouteProjects, 
                httpClient,
                serviceProvider)
        {
            _apiCompanyService = apiCompanyService;
            _apiProjectManagerService = apiProjectManagerService;
            _apiTaskHoursService = apiTaskHoursService;
            _apiProjectClientEngagementService = apiProjectClientEngagementService;
        }

        public async Task<Response<List<ProjectDto>>> SearchProjectsAsync(
            ProjectsCriteria criteria,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var companyList = new List<CompanyDto>();
                if (!string.IsNullOrEmpty(criteria.CompanyName))
                {
                    var companyCriteria = new CompaniesCriteria()
                    {
                        Name = criteria.CompanyName
                    };
                    var companies = await _apiCompanyService.SearchCompaniesAsync(
                        companyCriteria,
                        ApiRequester.Admin);
                    if (companies.Succeeded)
                    {
                        companyList = companies.Data;
                        criteria.CompanyId = companies.Data.FirstOrDefault()?.Id;
                    }
                }

                var apiEndPoint = $"/{ ApiRoute }/search";
                var apiResponse = await ApiHttpClient().PostAsync(apiEndPoint,
                    SerializeRequestPayload(criteria));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                var baseResponse = await MapApiCollectionResponseAsync<ProjectDto>(apiResponse.Content);

                if (companyList.IsNullOrEmpty())
                {
                    var companyCriteria = new CompaniesCriteria()
                    {
                        Ids = baseResponse.Data
                        .Where(project => project.CompanyId.HasValue)
                        .Select(project => project.CompanyId.Value)
                        .Distinct()
                    };
                    var companies = await _apiCompanyService.SearchCompaniesAsync(
                        companyCriteria,
                        ApiRequester.Admin);
                    if (companies.Succeeded)
                        companyList = companies.Data;
                }

                var projectManagerCriteria = new ProjectManagersCriteria()
                {
                    Ids = baseResponse.Data
                        .Where(project => project.ProjectManagerId.HasValue)
                        .Select(project => project.ProjectManagerId.Value)
                        .Distinct()
                };
                var projectManagers = await _apiProjectManagerService.SearchProjectManagersAsync(
                    projectManagerCriteria,
                    ApiRequester.Admin);

                foreach (var project in baseResponse.Data)
                {
                    var companyData = companyList
                        .FirstOrDefault(company => company.Id == project.CompanyId);
                    if (companyData != null)
                        project.CompanyName = companyData.Name;

                    var projectManagerData = projectManagers.Data
                        .FirstOrDefault(projectManager => projectManager.Id == project.ProjectManagerId);
                    if (projectManagerData != null)
                        project.ProjectManagerName = projectManagerData.UserFullName;

                    // TODO (Elliot --- Check if used)
                    //if (request.IncludeActualHours)
                    //    await UpdateActualHoursAsync(project.Tasks);
                }

                return baseResponse;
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

                var baseResponse = await MapApiEntityResponseAsync<ProjectDetailsDto>(apiResponse.Content);
                if (baseResponse.Data.CompanyId.HasValue)
                {
                    var companyResponse = await _apiCompanyService.GetCompanyAsync(
                        baseResponse.Data.CompanyId.Value,
                        ApiRequester.Admin);
                    if (companyResponse.Succeeded && companyResponse.Data != null)
                    {
                        baseResponse.Data.Company = companyResponse.Data;
                        baseResponse.Data.CompanyName = companyResponse.Data.Name;
                    }
                }

                if (baseResponse.Data.ProjectManagerId.HasValue)
                {
                    var projectManagerResponse = await _apiProjectManagerService.GetProjectManagerAsync(
                        baseResponse.Data.ProjectManagerId.Value,
                        ApiRequester.Admin);
                    if (projectManagerResponse.Succeeded && projectManagerResponse.Data != null)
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
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectDetailsDto>(exception.Message);
            }
        }

        public async Task<Response<ProjectDto>> CloneProjectAsync(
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
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectDto>(exception.Message);
            }
        }

        public async Task<Response<List<ProjectTaskDto>>> GetAllProjectTasksAsync(
            Guid id,
            TasksCriteria criteria)
        {
            try
            {
                var response = await ApiHttpClient(ApiRequester.Admin).GetAsync(
                    $"/{ ApiRoute }/{ id }/tasks{ criteria.ToQueryParameter() }");
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError));

                var tasks = await MapApiCollectionResponseAsync<ProjectTaskDto>(response.Content);
                // TODO (Elliot --- Check if used)
                //if (criteria.IncludeActualHours)
                //    await UpdateActualHoursAsync(tasks.Data);

                return tasks;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ProjectTaskDto>(exception.Message);
            }
        }

        public async Task<Response<ProjectTaskDto>> GetProjectTaskAsync(Guid id, Guid taskId)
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
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectTaskDto>(exception.Message);
            }
        }

        public async Task<Response<List<ProjectTaskDto>>> SaveProjectTasksAsync(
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
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ProjectTaskDto>(exception.Message);
            }
        }

        public async Task<Response<ProjectTaskDto>> CreateProjectTaskAsync(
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
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectTaskDto>(exception.Message);
            }
        }

        public async Task<Response<ProjectTaskDto>> UpdateProjectTaskAsync(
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
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectTaskDto>(exception.Message);
            }
        }

        public async Task<Response<ProjectTaskDto>> DeleteProjectTaskAsync(Guid id, Guid taskId)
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
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectTaskDto>(exception.Message);
            }
        }

        public async Task<Response<EntitySummaryResponseDto>> SearchTaskIdsByProjects(EntitySummaryRequestDto request)
        {
            try
            {
                var route = $"/{ ApiRoute }/search-task-ids";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(route, SerializeRequestPayload(request));

                return apiResponse.IsSuccessStatusCode ?
                     await MapApiEntityResponseAsync<EntitySummaryResponseDto>(apiResponse.Content) :
                     MapApiErrorEntityResponse<EntitySummaryResponseDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<EntitySummaryResponseDto>(exception.Message);
            }
        }

        public async Task<Response<ProjectDetailsDto>> CreateProjectAsync(
            ProjectCreateDto payload)
        {
            return await CreateEntityAsync<ProjectDetailsDto, ProjectCreateDto>(payload, ApiRequester.Admin);
        }

        public async Task<Response<ProjectDetailsDto>> UpdateProjectAsync(
            Guid id,
            ProjectUpdateDto payload)
        {
            return await UpdateEntityAsync<ProjectDetailsDto, ProjectUpdateDto>(id, payload, ApiRequester.Admin);
        }

        public async Task<Response<ProjectDetailsDto>> DeleteProjectAsync(
            Guid id)
        {

            await DeleteRelatedAttachmentsByProjectId(id);

            return await DeleteEntityAsync<ProjectDetailsDto>(id, ApiRequester.Admin);
        }

        private async Task UpdateActualHoursAsync(ProjectTaskDto task)
        {
            var tasks = new[] { task };
            var allTasks = TaskUtility.GetAllTasks(tasks);
            var entriesCriteria = new TimesheetEntriesCriteria() { TaskIds = allTasks.Select(task => task.Id) };
            var taskActualHoursResponse = await _apiTaskHoursService.GetTaskActualHoursAsync(entriesCriteria);
            if (taskActualHoursResponse.Succeeded && !taskActualHoursResponse.Data.IsNullOrEmpty())
            {
                var taskActualHours = taskActualHoursResponse.Data;
                TaskUtility.UpdateTaskActualHours(tasks, taskActualHours);
            }
        }

        private async Task UpdateActualHoursAsync(IEnumerable<ProjectTaskDto> tasks)
        {
            var allTasks = TaskUtility.GetAllTasks(tasks);
            var entriesCriteria = new TimesheetEntriesCriteria() { TaskIds = allTasks.Select(task => task.Id) };
            var taskActualHoursResponse = await _apiTaskHoursService.GetTaskActualHoursAsync(entriesCriteria);
            if (taskActualHoursResponse.Succeeded && !taskActualHoursResponse.Data.IsNullOrEmpty())
            {
                var taskActualHours = taskActualHoursResponse.Data;
                TaskUtility.UpdateTaskActualHours(tasks, taskActualHours);
            }
        }

        //public async Task<Response<List<ProjectBudgetDto>>> GetProjectBudgetAsync(
        //   Guid id,
        //   ProjectBudgetCriteriaDto criteria)
        //{
        //    try
        //    {
        //        var apiEndpoint = $"/{ApiRoute}/{id}/project-budget/{criteria.ToQueryParameter()}";
        //        var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
        //        if (!apiResponse.IsSuccessStatusCode)
        //            throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndpoint));

        //        return await MapApiEntityResponseAsync<List<ProjectBudgetDto>>(apiResponse.Content);
        //    }
        //    catch (Exception exception)
        //    {
        //        Logger.LogError(exception.Message);
        //        return MapApiErrorEntityResponse<List<ProjectBudgetDto>>(exception.Message);
        //    }
        //}

        //public async Task<Response<ProjectBudgetDto>> GetProjectBudgetAsync(
        //    Guid id,
        //    Guid projectBudgetId)
        //{
        //    try
        //    {
        //        var apiEndpoint = $"/{ApiRoute}/{id}/project-budget/{projectBudgetId}";
        //        var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
        //        if (!apiResponse.IsSuccessStatusCode)
        //            throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, apiEndpoint,
        //                projectBudgetId));

        //        return await MapApiEntityResponseAsync<ProjectBudgetDto>(apiResponse.Content);
        //    }
        //    catch (Exception exception)
        //    {
        //        Logger.LogError(exception.Message);
        //        return MapApiErrorEntityResponse<ProjectBudgetDto>(exception.Message);
        //    }
        //}

        //public async Task<Response<ProjectBudgetDto>> CreateProjectBudgetAsync(
        //    Guid id,
        //    ProjectBudgetCreateDto createPayload)
        //{
        //    try
        //    {
        //        var route = $"/{ ApiRoute }/{ id }/project-budget";
        //        var response = await ApiHttpClient(ApiRequester.Admin)
        //            .PostAsync(route, SerializeRequestPayload(createPayload));
        //        if (!response.IsSuccessStatusCode)
        //            throw new Exception(Resource.GetString(CoreResource.CreateEntityError, route));

        //        return await MapApiEntityResponseAsync<ProjectBudgetDto>(response.Content);
        //    }
        //    catch (Exception exception)
        //    {
        //        Logger.LogError(exception.Message);
        //        return MapApiErrorEntityResponse<ProjectBudgetDto>(exception.Message);
        //    }
        //}

        //public async Task<Response<ProjectBudgetDto>> UpdateProjectBudgetAsync(
        //    Guid id,
        //    Guid projectBudgetId,
        //    ProjectBudgetUpdateDto updatePayload)
        //{
        //    try
        //    {
        //        var route = $"/{ ApiRoute }/{ id }/project-budget/{projectBudgetId}";
        //        var response = await ApiHttpClient(ApiRequester.Admin)
        //            .PutAsync(route, SerializeRequestPayload(updatePayload));
        //        if (!response.IsSuccessStatusCode)
        //            throw new Exception(Resource.GetString(CoreResource.UpdateEntityError, route));

        //        return await MapApiEntityResponseAsync<ProjectBudgetDto>(response.Content);
        //    }
        //    catch (Exception exception)
        //    {
        //        Logger.LogError(exception.Message);
        //        return MapApiErrorEntityResponse<ProjectBudgetDto>(exception.Message);
        //    }
        //}

        //public async Task<Response<ProjectBudgetDto>> DeleteProjectBudgetAsync(Guid id, Guid projectBudgetId)
        //{
        //    try
        //    {
        //        var route = $"/{ ApiRoute }/{ id }/project-budget/{projectBudgetId}";
        //        var response = await ApiHttpClient(ApiRequester.Admin)
        //            .DeleteAsync(route);
        //        if (!response.IsSuccessStatusCode)
        //            throw new Exception(Resource.GetString(CoreResource.DeleteEntityError, route));

        //        return await MapApiEntityResponseAsync<ProjectBudgetDto>(response.Content);
        //    }
        //    catch (Exception exception)
        //    {
        //        Logger.LogError(exception.Message);
        //        return MapApiErrorEntityResponse<ProjectBudgetDto>(exception.Message);
        //    }
        //}

        private async Task<Response<ProjectDetailsDto>> DeleteRelatedAttachmentsByProjectId(Guid id)
        {
            try
            {
                var purchaseOrdersResponse = await _apiProjectClientEngagementService.GetClientPurchaseOrderAsync(id,
                    new ClientPurchaseOrderCriteriaDto());
                if (!purchaseOrdersResponse.Failed && !purchaseOrdersResponse.Data.IsNullOrEmpty())
                {
                    foreach (var purchaseOrder in purchaseOrdersResponse.Data)
                    {
                        await _apiProjectClientEngagementService.DeleteAttachmentsAsync(purchaseOrder.Id,
                            EntityType.Project);
                    }
                }


                var contractsResponse = await _apiProjectClientEngagementService.GetClientContractAsync(id,
                    new ClientContractCriteriaDto());
                if (!contractsResponse.Failed && !contractsResponse.Data.IsNullOrEmpty())
                {
                    foreach (var contracts in contractsResponse.Data)
                    {
                        await _apiProjectClientEngagementService.DeleteAttachmentsAsync(contracts.Id,
                            EntityType.Project);
                    }
                }

                return Response<ProjectDetailsDto>.Success(new ProjectDetailsDto());
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectDetailsDto>(exception.Message);
            }
        }
    }
}

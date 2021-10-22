using System;
using System.Collections.Generic;
using System.Linq;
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
    public class ApiProjectService : ApiClientBase, IApiProjectService
    {
        private readonly IApiCompanyService _apiCompanyService;
        private readonly IApiProjectManagerService _apiProjectManagerService;
        private readonly IApiTaskHoursService _apiTaskHoursService;

        public ApiProjectService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            IMapper mapper,
            ILogger<ApiProjectService> logger,
            IApiCompanyService apiCompanyService,
            IApiProjectManagerService apiProjectManagerService,
            IApiTaskHoursService apiTaskHoursService) :
          base(httpClient, httpClientOptions, apiConfig.ProjectUrl, ApiConstants.ApiRouteProjects, mapper, logger)
        {
            _apiCompanyService = apiCompanyService;
            _apiProjectManagerService = apiProjectManagerService;
            _apiTaskHoursService = apiTaskHoursService;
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
            return await DeleteEntityAsync<ProjectDetailsDto>(id, ApiRequester.Admin);
        }

        public async Task<Response<List<ClientPurchaseOrderDto>>> GetClientPurchaseOrderAsync(
            Guid id,
            ClientPurchaseOrderCriteriaDto criteria)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}/purchase-orders/{ criteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndpoint));

                return await MapApiEntityResponseAsync<List<ClientPurchaseOrderDto>>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ClientPurchaseOrderDto>>(exception.Message);
            }
        }

        public async Task<Response<ClientPurchaseOrderDto>> GetClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}/purchase-orders/{purchaseOrderId}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, apiEndpoint, purchaseOrderId));

                return await MapApiEntityResponseAsync<ClientPurchaseOrderDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ClientPurchaseOrderDto>(exception.Message);
            }
        }

        public async Task<Response<ClientPurchaseOrderDto>> CreateClientPurchaseOrderAsync(
            Guid id,
            ClientPurchaseOrderCreateDto createPayload)
        {
            try
            {
                var route = $"/{ ApiRoute }/{ id }/purchase-orders";
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(route, SerializeRequestPayload(createPayload));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.CreateEntityError, route));

                return await MapApiEntityResponseAsync<ClientPurchaseOrderDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ClientPurchaseOrderDto>(exception.Message);
            }
        }

        public async Task<Response<ClientPurchaseOrderDto>> UpdateClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId,
            ClientPurchaseOrderUpdateDto updatePayload)
        {
            try
            {
                var route = $"/{ ApiRoute }/{ id }/purchase-orders/{purchaseOrderId}";
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .PutAsync(route, SerializeRequestPayload(updatePayload));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.UpdateEntityError, route));

                return await MapApiEntityResponseAsync<ClientPurchaseOrderDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ClientPurchaseOrderDto>(exception.Message);
            }
        }

        public async Task<Response<List<ClientContractDto>>> GetClientContractAsync(
            Guid id,
            ClientContractCriteriaDto criteria)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}/contracts/{criteria.ToQueryParameter()}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndpoint));

                return await MapApiEntityResponseAsync<List<ClientContractDto>>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ClientContractDto>>(exception.Message);
            }
        }

        public async Task<Response<ClientContractDto>> GetClientContractAsync(
            Guid id,
            Guid contractId)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}/contracts/{contractId}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, apiEndpoint, contractId));

                return await MapApiEntityResponseAsync<ClientContractDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ClientContractDto>(exception.Message);
            }
        }

        public async Task<Response<ClientContractDto>> CreateClientContractAsync(
            Guid id,
            ClientContractCreateDto createPayload)
        {
            try
            {
                var route = $"/{ ApiRoute }/{ id }/contracts";
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(route, SerializeRequestPayload(createPayload));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.CreateEntityError, route));

                return await MapApiEntityResponseAsync<ClientContractDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ClientContractDto>(exception.Message);
            }
        }

        public async Task<Response<ClientContractDto>> UpdateClientContractAsync(
            Guid id,
            Guid contractId,
            ClientContractUpdateDto updatePayload)
        {
            try
            {
                var route = $"/{ ApiRoute }/{ id }/contracts/{contractId}";
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .PutAsync(route, SerializeRequestPayload(updatePayload));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.UpdateEntityError, route));

                return await MapApiEntityResponseAsync<ClientContractDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ClientContractDto>(exception.Message);
            }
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
            var entriesCriteria =  new TimesheetEntriesCriteria() { TaskIds = allTasks.Select(task => task.Id) };
            var taskActualHoursResponse = await _apiTaskHoursService.GetTaskActualHoursAsync(entriesCriteria);
            if (taskActualHoursResponse.Succeeded && !taskActualHoursResponse.Data.IsNullOrEmpty())
            {
                var taskActualHours = taskActualHoursResponse.Data;
                TaskUtility.UpdateTaskActualHours(tasks, taskActualHours);
            }
        }
    }
}

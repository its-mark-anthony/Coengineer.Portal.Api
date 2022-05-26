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
        private readonly IApiApprovalPathService _apiApprovalPathService;

        public ApiProjectService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig,

            IApiCompanyService apiCompanyService,
            IApiProjectManagerService apiProjectManagerService,
            IApiTaskHoursService apiTaskHoursService,
            IApiProjectClientEngagementService apiProjectClientEngagementService,
            IApiApprovalPathService apiApprovalPathService)
            : base(apiConfig.AdministrationUrl, 
                ApiConstants.ApiRouteProjects, 
                httpClient,
                serviceProvider)
        {
            _apiCompanyService = apiCompanyService;
            _apiProjectManagerService = apiProjectManagerService;
            _apiTaskHoursService = apiTaskHoursService;
            _apiProjectClientEngagementService = apiProjectClientEngagementService;
            _apiApprovalPathService = apiApprovalPathService;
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
                    var companyCriteria = new CompaniesCriteriaDto()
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
                    var companyCriteria = new CompaniesCriteriaDto()
                    {
                        Ids = baseResponse.Data
                        .Where(project => project.CompanyId.HasValue)
                        .Select(project => project.CompanyId.Value)
                        .Distinct()
                        .ToList()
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

                //Get Approval Path
                var entityModuleCriteria = new EntityModuleApprovalPathsCriteria()
                {
                    EntityType = EntityType.Project
                };
                var approvalPathResponse = await _apiApprovalPathService.GetEntityApprovalPathsAsync(entityModuleCriteria);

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

                    project.EntityModuleApprovalPath = approvalPathResponse.Data
                        .FirstOrDefault(path => path.EntityId == project.Id);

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

                //Get Approval Path
                var criteria = new EntityModuleApprovalPathsCriteria()
                {
                    EntityId = id,
                    EntityType = EntityType.Project
                };
                var approvalPathResponse = await _apiApprovalPathService.GetEntityApprovalPathsAsync(criteria);
                baseResponse.Data.EntityModuleApprovalPath = approvalPathResponse.Data?.FirstOrDefault();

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

        public async Task<Response<ProjectDetailsDto>> CreateProjectAsync(
            ProjectCreateDto payload)
        {
            var createResponse = await CreateEntityAsync<ProjectDetailsDto, ProjectCreateDto>(payload, ApiRequester.Admin);
            if (createResponse.Succeeded)
            {
                //Create Approval Path
                var approvalCreate = Mapper.Map<EntityModuleApprovalPathCreateDto>(payload.EntityModuleApprovalPath);
                approvalCreate.EntityId = createResponse.Data.Id;
                approvalCreate.EntityType = EntityType.Project;
                var createApprovalResponse = await _apiApprovalPathService.AssignEntityApprovalPathAsync(approvalCreate);
                if (createApprovalResponse.Succeeded)
                    createResponse.Data.EntityModuleApprovalPath = createApprovalResponse.Data;
            }
            return createResponse;
        }

        public async Task<Response<ProjectDetailsDto>> UpdateProjectAsync(
            Guid id,
            ProjectUpdateDto payload)
        {
            var updateResponse = await UpdateEntityAsync<ProjectDetailsDto, ProjectUpdateDto>(id, payload, ApiRequester.Admin);
            if (updateResponse.Failed)
                return updateResponse;

            // Update Approval Path
            updateResponse.Data.EntityModuleApprovalPath = await SaveProjectApprovalPath(
                updateResponse.Data.Id, payload.EntityModuleApprovalPath);

            return updateResponse;
        }

        public async Task<Response<ProjectDetailsDto>> DeleteProjectAsync(
            Guid id)
        {
            var deleteResponse = await DeleteRelatedAttachmentsByProjectId(id);
            if (deleteResponse.Succeeded)
            {
                // Delete Approval Path
                var criteria = new EntityModuleApprovalPathsCriteria()
                {
                    EntityId = id,
                    EntityType = EntityType.Project
                };
                var getApprovalResponse = await _apiApprovalPathService.GetEntityApprovalPathsAsync(criteria);
                foreach (var approval in getApprovalResponse.Data)
                    await _apiApprovalPathService.DeleteEntityApprovalPathAsync(approval.Id);
            }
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

        private async Task<Response<ProjectDetailsDto>> DeleteRelatedAttachmentsByProjectId(Guid id)
        {
            try
            {
                var purchaseOrdersResponse = await _apiProjectClientEngagementService.GetClientPurchaseOrderAsync(
                    id,
                    new ProjectClientPurchaseOrderCriteriaDto());
                if (!purchaseOrdersResponse.Failed && !purchaseOrdersResponse.Data.IsNullOrEmpty())
                    foreach (var purchaseOrder in purchaseOrdersResponse.Data)
                        await _apiProjectClientEngagementService.DeleteAttachmentsAsync(
                            purchaseOrder.Id,
                            EntityType.Project);

                var contractsResponse = await _apiProjectClientEngagementService.GetClientContractAsync(
                    id,
                    new ProjectClientContractCriteriaDto());
                if (!contractsResponse.Failed && !contractsResponse.Data.IsNullOrEmpty())
                    foreach (var contracts in contractsResponse.Data)
                        await _apiProjectClientEngagementService.DeleteAttachmentsAsync(
                            contracts.Id,
                            EntityType.Project);

                return Response<ProjectDetailsDto>.Success(new ProjectDetailsDto());
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectDetailsDto>(exception.Message);
            }
        }

        private async Task<EntityModuleApprovalPathDto> SaveProjectApprovalPath(
            Guid projectId,
            ProjectApprovalPathSaveDto projectApprovalPathDto)
        {
            if (Equals(projectApprovalPathDto, null))
                return null;

            if (projectApprovalPathDto.Id.HasValue)
            {
                // Get existing approval path
                var getApprovalPath = await _apiApprovalPathService.GetEntityApprovalPathsAsync(
                    new EntityModuleApprovalPathsCriteria() { Id = projectApprovalPathDto.Id.Value });
                if (getApprovalPath.Failed || getApprovalPath.Data.IsNullOrEmpty())
                    return null;

                // compare existing and new approval path
                var approvalPath = getApprovalPath.Data.FirstOrDefault();
                if (Equals(approvalPath.ApprovalPath.Id, projectApprovalPathDto.ApprovalPathId) &&
                    Equals(approvalPath.Module.Id, projectApprovalPathDto.ModuleId))
                        return approvalPath;

                // Change in data, remove previous approval path
                await _apiApprovalPathService.DeleteEntityApprovalPathAsync(approvalPath.Id);
            }

            // Create new Approval Path
            var approvalCreate = Mapper.Map<EntityModuleApprovalPathCreateDto>(projectApprovalPathDto);
            approvalCreate.EntityId = projectId;
            approvalCreate.EntityType = EntityType.Project;
            var createApprovalResponse = await _apiApprovalPathService.AssignEntityApprovalPathAsync(approvalCreate);
            if (createApprovalResponse.Failed)
                return null;

            return createApprovalResponse.Data;
        }
    }
}

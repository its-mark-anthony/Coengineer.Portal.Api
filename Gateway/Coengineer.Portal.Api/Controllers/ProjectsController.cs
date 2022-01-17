using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Project controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteProjects)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class ProjectsController : ApiControllerBase
    {
        private readonly IApiProjectService _apiProjectService;
        private readonly IApiProjectClientEngagementService _apiProjectClientEngagementService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiProjectService">API Project Service</param>
        public ProjectsController(
            IMapper mapper,
            ILogger<ProjectsController> logger,
            IApiProjectService apiProjectService,
            IApiProjectClientEngagementService apiProjectClientEngagementService)
            : base(logger, mapper)
        {
            _apiProjectService = apiProjectService;
            _apiProjectClientEngagementService = apiProjectClientEngagementService;
        }

        /// <summary>
        /// Get the list of projects
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [AuthorizePermission(PermissionCode.ProjectView)]
        [ProducesResponseType(typeof(Response<List<ProjectDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] ProjectsCriteriaDto criteria)
        {
            var apiCriteria = mapper.Map<ProjectsCriteria>(criteria);
            var response = await _apiProjectService.SearchProjectsAsync(apiCriteria, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the project details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        [AuthorizePermission(PermissionCode.ProjectView)]
        [ProducesResponseType(typeof(Response<ProjectDetailsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _apiProjectService.GetProjectAsync(id, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the project
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        [ProducesResponseType(typeof(Response<ProjectDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProjectDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> CreateAsync([FromBody] ProjectCreateDto payload)
        {
            var response = await _apiProjectService.CreateProjectAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the project by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPut]
        [Route("{id}")]
        [ProducesResponseType(typeof(Response<ProjectDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProjectDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ProjectUpdateDto payload)
        {
            var response = await _apiProjectService.UpdateProjectAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the project by id
        /// </summary>
        /// <param name="id">Id of the target entity to be deleted.</param>
        [HttpDelete]
        [Route("{id}")]
        [ProducesResponseType(typeof(Response<ProjectDetailsDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var response = await _apiProjectService.DeleteProjectAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Clones the project by id and provided payload
        /// </summary>
        /// <param name="id">Id of the target entity to be cloned</param>
        /// <param name="payload">Information of the cloned project</param>
        [HttpPost]
        [Route("{id}/clone")]
        [ProducesResponseType(typeof(Response<ProjectDetailsDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> CloneAsync(Guid id, [FromBody] ProjectCloneDto payload)
        {
            var response = await _apiProjectService.CloneProjectAsync(id, payload, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of project tasks
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("{id}/tasks")]
        [ProducesResponseType(typeof(Response<List<ProjectTaskDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetAllProjectTasksAsync(
            Guid id,
            [FromQuery] TasksCriteriaDto criteria)
        {
            var apiCriteria = mapper.Map<TasksCriteria>(criteria);
            var response = await _apiProjectService.GetAllProjectTasksAsync(id, apiCriteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the project task details by id
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="taskId">Project Task Id</param>
        [HttpGet]
        [Route("{id}/tasks/{taskId}")]
        [ProducesResponseType(typeof(Response<ProjectTaskDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetProjectTaskAsync(Guid id, Guid taskId)
        {
            var response = await _apiProjectService.GetProjectTaskAsync(id, taskId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the project task
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="createPayload">Entity payload to create.</param>
        [HttpPost]
        [Route("{id}/tasks")]
        [ProducesResponseType(typeof(Response<ProjectTaskDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> CreateProjectTaskAsync(
            Guid id,
            [FromBody] ProjectTaskCreateDto createPayload)
        {
            var response = await _apiProjectService.CreateProjectTaskAsync(id, createPayload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the project by id
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="taskId">Task Id to be updated.</param>
        /// <param name="updatePayload">Payload to update the Project Task.</param>
        [HttpPut]
        [Route("{id}/tasks/{taskId}")]
        [ProducesResponseType(typeof(Response<ProjectTaskDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> UpdateProjectTaskAsync(
            Guid id,
            Guid taskId,
            [FromBody] ProjectTaskUpdateDto updatePayload)
        {
            var response = await _apiProjectService.UpdateProjectTaskAsync(id, taskId, updatePayload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the project task by id
        /// </summary>
        /// <param name="id">Project Task</param>
        /// <param name="taskId">Task Id to be Deleted</param>
        [HttpDelete]
        [Route("{id}/tasks/{taskId}")]
        [ProducesResponseType(typeof(Response<ProjectTaskDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> DeleteProjectTaskAsync(Guid id, Guid taskId)
        {
            var response = await _apiProjectService.DeleteProjectTaskAsync(id, taskId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Purchase Orders related to the project
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("{id}/client-purchase-orders")]
        [ProducesResponseType(typeof(Response<List<ClientPurchaseOrderDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetProjectClientPurchaseOrderAsync(Guid id,
            [FromQuery] ClientPurchaseOrderCriteriaDto criteria)
        {
            var response = await _apiProjectClientEngagementService.GetClientPurchaseOrderAsync(id, criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the Purchase Orders by Id
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="purchaseOrderId">Client Purchase Order Id</param>
        [HttpGet]
        [Route("{id}/client-purchase-orders/{purchaseOrderId}")]
        [ProducesResponseType(typeof(Response<ClientPurchaseOrderDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetProjectClientPurchaseOrderAsync(Guid id, Guid purchaseOrderId)
        {
            var response = await _apiProjectClientEngagementService.GetClientPurchaseOrderAsync(id, purchaseOrderId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates Purchase Orders related to the project
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="createPayload">Entity payload to create.</param>
        [HttpPost]
        [Route("{id}/client-purchase-orders")]
        [ProducesResponseType(typeof(Response<ClientPurchaseOrderDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> CreateClientPurchaseOrderAsync(Guid id,
            [FromBody] ClientPurchaseOrderCreateDto createPayload)
        {
            var response = await _apiProjectClientEngagementService.CreateClientPurchaseOrderAsync(id, createPayload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the Purchase Order by Id
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="purchaseOrderId">Client Purchase Order Id</param>
        /// <param name="updatePayload">Payload to update the Project Client Purchase Order.</param>
        [HttpPut]
        [Route("{id}/client-purchase-orders/{purchaseOrderId}")]
        [ProducesResponseType(typeof(Response<ClientPurchaseOrderDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> UpdateProjectPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId,
            [FromBody] ClientPurchaseOrderUpdateDto updatePayload)
        {
            var response = await _apiProjectClientEngagementService.UpdateClientPurchaseOrderAsync(id, purchaseOrderId, updatePayload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the Project Order by id
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="purchaseOrderId">Purchase Order Id</param>
        [HttpDelete]
        [Route("{id}/client-purchase-orders/{purchaseOrderId}")]
        [ProducesResponseType(typeof(Response<ClientPurchaseOrderDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> DeleteProjectPurchaseOrderAsync(Guid id, Guid purchaseOrderId)
        {
            var response = await _apiProjectClientEngagementService.DeleteClientPurchaseOrderAsync(id, purchaseOrderId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Contracts related to the project
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("{id}/client-contracts")]
        [ProducesResponseType(typeof(Response<List<ClientContractDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetProjectClientContractAsync(
            Guid id,
            [FromQuery] ClientContractCriteriaDto criteria)
        {
            var response = await _apiProjectClientEngagementService.GetClientContractAsync(id, criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the  Contract by Id
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="contractId">Client Contract Id</param>
        [HttpGet]
        [Route("{id}/client-contracts/{contractId}")]
        [ProducesResponseType(typeof(Response<ClientContractDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetProjectClientContractAsync(Guid id, Guid contractId)
        {
            var response = await _apiProjectClientEngagementService.GetClientContractAsync(id, contractId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates Contracts related to the project
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("{id}/client-contracts")]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        [ProducesResponseType(typeof(Response<ClientContractDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> CreateClientContractAsync(Guid id, [FromBody] ClientContractCreateDto payload)
        {
            var response = await _apiProjectClientEngagementService.CreateClientContractAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the Contracts by id
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="contractId">Client Contract Id</param>
        /// <param name="updatePayload">Payload to update the Project Client Contract.</param>
        [HttpPut]
        [Route("{id}/client-contracts/{contractId}")]
        [ProducesResponseType(typeof(Response<ClientContractDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> UpdateProjectContractAsync(
            Guid id,
            Guid contractId,
            [FromBody] ClientContractUpdateDto updatePayload)
        {
            var response = await _apiProjectClientEngagementService.UpdateClientContractAsync(id, contractId, updatePayload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the Project Budget by id
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="contractId">Contract Id</param>
        [HttpDelete]
        [Route("{id}/client-contracts/{contractId}")]
        [ProducesResponseType(typeof(Response<ClientContractDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> DeleteProjectContractAsync(Guid id, Guid contractId)
        {
            var response = await _apiProjectClientEngagementService.DeleteClientContractAsync(id, contractId);
            return ApiResponse(response);
        }

        ///// <summary>
        ///// Gets the list of Budgets related to the project
        ///// </summary>
        ///// <param name="id">Project Id</param>
        ///// <param name="criteria">Search Criteria</param>
        //[HttpGet]
        //[Route("{id}/project-budget")]
        //[ProducesResponseType(typeof(Response<List<ProjectBudgetDto>>), (int)HttpStatusCode.OK)]
        //[AuthorizePermission(PermissionCode.ProjectView)]
        //public async Task<IActionResult> GetProjectBudgetsAsync(
        //    Guid id,
        //    [FromQuery] ProjectBudgetCriteriaDto criteria)
        //{
        //    var response = await _apiProjectService.GetProjectBudgetAsync(id, criteria);
        //    return ApiResponse(response);
        //}

        ///// <summary>
        ///// Gets the Project Budget by Id
        ///// </summary>
        ///// <param name="id">Project Id</param>
        ///// <param name="projectBudgetId">Project Budget Id</param>
        //[HttpGet]
        //[Route("{id}/project-budget/{projectBudgetId}")]
        //[ProducesResponseType(typeof(Response<ProjectBudgetDto>), (int)HttpStatusCode.OK)]
        //[AuthorizePermission(PermissionCode.ProjectView)]
        //public async Task<IActionResult> GetProjectBudgetsAsync(Guid id, Guid projectBudgetId)
        //{
        //    var response = await _apiProjectService.GetProjectBudgetAsync(id, projectBudgetId);
        //    return ApiResponse(response);
        //}

        ///// <summary>
        ///// Creates Project Budget related to the project
        ///// </summary>
        ///// <param name="id">Project Id</param>
        ///// <param name="payload">Entity payload to create.</param>
        //[HttpPost]
        //[Route("{id}/project-budget")]
        //[AuthorizePermission(PermissionCode.ProjectEdit)]
        //[ProducesResponseType(typeof(Response<ProjectBudgetDto>), (int)HttpStatusCode.OK)]
        //public async Task<IActionResult> CreateProjectBudgetAsync(Guid id, [FromBody] ProjectBudgetCreateDto payload)
        //{
        //    var response = await _apiProjectService.CreateProjectBudgetAsync(id, payload);
        //    return ApiResponse(response);
        //}

        ///// <summary>
        ///// Updates the Project Budget by id
        ///// </summary>
        ///// <param name="id">Project Id</param>
        ///// <param name="projectBudgetId">Project Budget Id</param>
        ///// <param name="updatePayload">Payload to update the Project Budget.</param>
        //[HttpPut]
        //[Route("{id}/project-budget/{projectBudgetId}")]
        //[ProducesResponseType(typeof(Response<ProjectTaskDto>), (int)HttpStatusCode.OK)]
        //[AuthorizePermission(PermissionCode.ProjectEdit)]
        //public async Task<IActionResult> UpdateProjectBudgetAsync(
        //    Guid id,
        //    Guid projectBudgetId,
        //    [FromBody] ProjectBudgetUpdateDto updatePayload)
        //{
        //    var response = await _apiProjectService.UpdateProjectBudgetAsync(id, projectBudgetId, updatePayload);
        //    return ApiResponse(response);
        //}

        ///// <summary>
        ///// Deletes the Project Budget by id
        ///// </summary>
        ///// <param name="id">Project Id</param>
        ///// <param name="projectBudgetId">Project Budget Id</param>
        //[HttpDelete]
        //[Route("{id}/project-budget/{projectBudgetId}")]
        //[ProducesResponseType(typeof(Response<ProjectTaskDto>), (int)HttpStatusCode.OK)]
        //[AuthorizePermission(PermissionCode.ProjectEdit)]
        //public async Task<IActionResult> DeleteProjectBudgetAsync(Guid id, Guid projectBudgetId)
        //{
        //    var response = await _apiProjectService.DeleteProjectBudgetAsync(id, projectBudgetId);
        //    return ApiResponse(response);
        //}
    }
}
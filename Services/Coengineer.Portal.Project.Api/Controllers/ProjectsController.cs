using System;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.Domain;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Project.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("projects")]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;
        private readonly ITaskService _taskService;
        private readonly IClientEngagementService _clientEngagementService;
        //private readonly IBudgetService _budgetService;

        public ProjectsController(
            IProjectService projectService,
            ITaskService taskService,
            IClientEngagementService clientEngagementService
            //IBudgetService budgetService
            )
        {
            // TODO(apascual): Separate the TaskService, and create TaskController
            _projectService = projectService;
            _taskService = taskService;
            _clientEngagementService = clientEngagementService;
            //_budgetService = budgetService;
        }

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchAsync(
            [FromBody] ProjectsCriteria criteria)
        {
            var dbRequest = new Request<ProjectsCriteria>(criteria);
            var projects = await _projectService.GetProjectsAsync(dbRequest);
            return Ok(projects);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var project = await _projectService.GetProjectAsync(id);
            return Ok(project);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] ProjectCreateDto createEntity)
        {
            var createdEntity = await _projectService.CreateProjectAsync(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ProjectUpdateDto updateEntity)
        {
            var updatedEntity = await _projectService.UpdateProjectAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var deletedEntity = await _projectService.DeleteProjectAsync(id);
            return Ok(deletedEntity);
        }

        [HttpPost]
        [Route("search-task-ids")]
        public async Task<IActionResult> SearchTaskIds([FromBody] EntitySummaryRequestDto request)
        {
            var entitySummary = await _taskService.GetTaskIdsByProjects(request);
            return Ok(entitySummary);
        }

        [HttpPost]
        [Route("{id}/clone")]
        public async Task<IActionResult> CloneAsync(Guid id, [FromBody] ProjectCloneDto payload)
        {
            var clonedEntity = await _projectService.CloneEntityAsync(id, payload);
            return Ok(clonedEntity);
        }

        [HttpGet]
        [Route("{id}/tasks")]
        public async Task<IActionResult> GetAllTasksAsync(
            Guid id,
            [FromQuery] TasksCriteria criteria)
        {
            var dbRequest = new Request<TasksCriteria>(criteria);
            dbRequest.Criteria.ProjectId = id;
            var response = await _taskService.GetTasksAsync(dbRequest);
            return Ok(response);
        }

        [HttpGet]
        [Route("{id}/tasks/{taskId}")]
        public async Task<IActionResult> GetTaskAsync(
            Guid id,
            Guid taskId)
        {
            var response = await _taskService.GetTaskAsync(id, taskId);
            return Ok(response);
        }

        [HttpPost]
        [Route("{id}/tasks")]
        public async Task<IActionResult> CreateTaskAsync(
            Guid id,
            ProjectTaskCreateDto createPayload)
        {
            var response = await _taskService.CreateTaskAsync(id, createPayload);
            return Ok(response);
        }

        [HttpPut]
        [Route("{id}/tasks/{taskId}")]
        public async Task<IActionResult> UpdateTaskAsync(
            Guid id,
            Guid taskId,
            ProjectTaskUpdateDto updatePayload)
        {
            var response = await _taskService.UpdateTaskAsync(id, taskId, updatePayload);
            return Ok(response);
        }

        [HttpDelete]
        [Route("{id}/tasks/{taskId}")]
        public async Task<IActionResult> DeleteTaskAsync(
            Guid id,
            Guid taskId)
        {
            var response = await _taskService.DeleteTaskAsync(id, taskId);
            return Ok(response);
        }

        [HttpGet]
        [Route("{id}/client-purchase-order")]
        public async Task<IActionResult> GetClientPurchaseOrderAsync(
            Guid id,
            [FromQuery] ClientPurchaseOrderCriteria criteria)
        {
            var dbRequest = new Request<ClientPurchaseOrderCriteria>(criteria);
            var response = await _clientEngagementService.GetClientPurchaseOrderAsync(id, dbRequest);
            return Ok(response);
        }

        [HttpGet]
        [Route("{id}/client-purchase-order/{purchaseOrderId}")]
        public async Task<IActionResult> GetClientPurchaseOrdersAsync(Guid id, Guid purchaseOrderId)
        {
            var response = await _clientEngagementService.GetClientPurchaseOrderAsync(id, purchaseOrderId);
            return Ok(response);
        }

        [HttpPost]
        [Route("{id}/client-purchase-order")]
        public async Task<IActionResult> CreateClientPurchaseOrderAsync(
            Guid id,
            ClientPurchaseOrderCreateDto createPayload)
        {
            var response = await _clientEngagementService.CreateClientPurchaseOrderAsync(id, createPayload);
            return Ok(response);
        }

        [HttpPut]
        [Route("{id}/client-purchase-order/{purchaseOrderId}")]
        public async Task<IActionResult> UpdateClientPurchaseOrderAsync(Guid id, Guid purchaseOrderId,
            ClientPurchaseOrderUpdateDto updatePayload)
        {
            var response = await _clientEngagementService.UpdateClientPurchaseOrderAsync(
                id, purchaseOrderId, updatePayload);
            return Ok(response);
        }

        [HttpDelete]
        [Route("{id}/client-purchase-order/{purchaseOrderId}")]
        public async Task<IActionResult> DeleteClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId)
        {
            var response = await _clientEngagementService.DeleteClientPurchaseOrderAsync(id, purchaseOrderId);
            return Ok(response);
        }

        [HttpGet]
        [Route("{id}/client-contract")]
        public async Task<IActionResult> GetClientContractAsync(
            Guid id,
            [FromQuery] ClientContractCriteria criteria)
        {
            var dbRequest = new Request<ClientContractCriteria>(criteria);
            var response = await _clientEngagementService.GetClientContractAsync(id, dbRequest);
            return Ok(response);
        }

        [HttpGet]
        [Route("{id}/client-contracts/{contractId}")]
        public async Task<IActionResult> GetClientContractAsync(Guid id, Guid contractId)
        {
            var response = await _clientEngagementService.GetClientContractAsync(id, contractId);
            return Ok(response);
        }

        [HttpPost]
        [Route("{id}/client-contract")]
        public async Task<IActionResult> CreateClientContractAsync(Guid id,
            ClientContractCreateDto createPayload)
        {
            var response = await _clientEngagementService.CreateClientContractAsync(id, createPayload);
            return Ok(response);
        }

        [HttpPut]
        [Route("{id}/client-contract/{contractId}")]
        public async Task<IActionResult> UpdateClientContractAsync(Guid id, Guid contractId,
            ClientContractUpdateDto updatePayload)
        {
            var response = await _clientEngagementService.UpdateClientContractAsync(
                id, contractId, updatePayload);
            return Ok(response);
        }

        [HttpDelete]
        [Route("{id}/client-contract/{contractId}")]
        public async Task<IActionResult> DeleteClientContractAsync(
            Guid id,
            Guid contractId)
        {
            var response = await _clientEngagementService.DeleteClientContractAsync(id, contractId);
            return Ok(response);
        }

        //[HttpGet]
        //[Route("{id}/project-budget")]
        //public async Task<IActionResult> GetProjectBudgetAsync(
        //    Guid id,
        //    [FromQuery] ProjectBudgetCriteria criteria)
        //{
        //    var dbRequest = new Request<ProjectBudgetCriteria>(criteria);
        //    var response = await _budgetService.GetProjectBudget(id, dbRequest);
        //    return Ok(response);
        //}

        //[HttpGet]
        //[Route("{id}/project-budget/{projectBudgetId}")]
        //public async Task<IActionResult> GetProjectBudgetAsync(Guid id, Guid projectBudgetId)
        //{
        //    var response = await _budgetService.GetProjectBudget(id, projectBudgetId);
        //    return Ok(response);
        //}

        //[HttpPost]
        //[Route("{id}/project-budget")]
        //public async Task<IActionResult> CreateProjectBudgetAsync(
        //    Guid id,
        //    ProjectBudgetCreateDto createPayload)
        //{
        //    var response = await _budgetService.CreateProjectBudgetAsync(id, createPayload);
        //    return Ok(response);
        //}

        //[HttpPut]
        //[Route("{id}/project-budget/{projectBudgetId}")]
        //public async Task<IActionResult> UpdateProjectBudgetAsync(Guid id, Guid projectBudgetId,
        //    ProjectBudgetUpdateDto updatePayload)
        //{
        //    var response = await _budgetService.UpdateProjectBudgetAsync(
        //        id, projectBudgetId, updatePayload);
        //    return Ok(response);
        //}

        //[HttpDelete]
        //[Route("{id}/project-budget/{projectBudgetId}")]
        //public async Task<IActionResult> DeleteProjectBudgetAsync(
        //    Guid id,
        //    Guid projectBudgetId)
        //{
        //    var response = await _budgetService.DeleteProjectBudgetAsync(id, projectBudgetId);
        //    return Ok(response);
        //}
    }
}

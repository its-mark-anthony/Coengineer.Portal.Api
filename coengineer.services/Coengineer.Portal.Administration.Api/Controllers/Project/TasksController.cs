using System;
using System.Threading.Tasks;
using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteProjects)]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService taskService;

        public TasksController(
            ITaskService taskService)
        {
            this.taskService = taskService;
        }

        [HttpGet]
        [Route("{projectId}/tasks")]
        public async Task<IActionResult> GetTasksAsync(
            Guid projectId,
            [FromQuery] ProjectTasksCriteria criteria)
        {
            var dbRequest = new Request<ProjectTasksCriteria>(criteria);
            criteria.ProjectId = projectId;

            var response = await taskService.GetTasksAsync(dbRequest);
            return Ok(response);
        }

        [HttpPost]
        [Route("search/task-ids")]
        public async Task<IActionResult> SearchTaskIdsAsync(
            [FromBody] ProjectTaskIdRequestDto request)
        {
            var entitySummary = await taskService.GetTaskIdsByProjects(request);
            return Ok(entitySummary);
        }
    }
}

using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    /// <summary>
    /// Project tasks controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService taskService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="taskService">Project Task Service</param>
        public TasksController(ITaskService taskService)
        {
            this.taskService = taskService;
        }

        /// <summary>
        /// Get the list of project tasks
        /// </summary>
        /// <param name="projectId">The unique id of the project</param>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("projects/{projectId}/tasks")]
        [AuthorizePermission(PermissionCode.ProjectView)]
        [ProducesResponseType(typeof(Response<List<ProjectTaskDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetTasksAsync(Guid projectId, [FromQuery] ProjectTasksCriteriaDto criteria)
        {
            criteria.ProjectId = projectId;

            var response = await taskService.GetTasksAsync(criteria);
            return Ok(response);
        }

        /// <summary>
        /// Obtain Task Ids based on request
        /// </summary>
        /// <param name="request">Request Criteria</param>
        [HttpPost]
        [Route("projects/search/task-ids")]
        [AuthorizePermission(PermissionCode.ProjectView)]
        [ProducesResponseType(typeof(Response<List<ProjectTaskDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchTaskIdsAsync([FromBody] ProjectTaskIdRequestDto request)
        {
            var entitySummary = await taskService.GetTaskIdsByProjects(request);
            return Ok(entitySummary);
        }
    }
}

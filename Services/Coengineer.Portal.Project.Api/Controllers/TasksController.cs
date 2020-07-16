using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.Domain;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Project.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("tasks")]
    public class TasksController : ControllerBase
    { 
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest(query, page, pageSize);
            var projects = await _taskService.GetTasksAsync(dbRequest);
            return Ok(projects);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var project = await _taskService.GetTaskAsync(id);
            return Ok(project);
        }

        [HttpPost]
        [Route("get-by-ids")]
        public async Task<IActionResult> GetByIdListAsync([FromBody] IdListDto ids)
        {
            var tasks = await _taskService.GetTasksByIdListAsync(ids);
            return Ok(tasks);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] ProjectTaskCreateDto createEntity)
        {
            var createdEntity = await _taskService.CreateTaskAsync(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ProjectTaskUpdateDto updateEntity)
        {
            var updatedEntity = await _taskService.UpdateTaskAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var deletedEntity = await _taskService.DeleteTaskAsync(id);
            return Ok(deletedEntity);
        }
    }
}

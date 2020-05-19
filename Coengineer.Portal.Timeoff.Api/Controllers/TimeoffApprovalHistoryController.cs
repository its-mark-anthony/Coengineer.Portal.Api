using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Timeoff.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Timeoff.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("timeoff-approval-history")]
    public class TimeoffApprovalHistoryController : ControllerBase
    { 
        private readonly ITimeoffApprovalHistoryService _timeoffApprovalHistoryService;

        public TimeoffApprovalHistoryController(ITimeoffApprovalHistoryService taskService)
        {
            _timeoffApprovalHistoryService = taskService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest(query, page, pageSize);
            var projects = await _timeoffApprovalHistoryService.GetTimeoffApprovalHistoriesAsync(dbRequest);
            return Ok(projects);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var project = await _timeoffApprovalHistoryService.GetTimeoffApprovalHistoryAsync(id);
            return Ok(project);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] TimeoffApprovalHistoryCreateDto createEntity)
        {
            var createdEntity = await _timeoffApprovalHistoryService.CreateTimeoffApprovalHistoryAsync(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] TimeoffApprovalHistoryUpdateDto updateEntity)
        {
            var updatedEntity = await _timeoffApprovalHistoryService.UpdateTimeoffApprovalHistoryAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var deletedEntity = await _timeoffApprovalHistoryService.DeleteTimeoffApprovalHistoryAsync(id);
            return Ok(deletedEntity);
        }
    }
}

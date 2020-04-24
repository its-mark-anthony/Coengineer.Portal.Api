using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.User.Api.Controllers
{
    [ApiController]
    [Route("timesheet-approval-histories")]
    public class TimesheetApprovalHistoryController : ControllerBase
    { 
        private readonly ITimesheetApprovalHistoryService _approvalMappingService;

        public TimesheetApprovalHistoryController(ITimesheetApprovalHistoryService approvalService)
        {
            _approvalMappingService = approvalService;
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var entity = await _approvalMappingService.GetTimesheetApprovalHistoryAsync(id);
            return Ok(entity);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var entities = await _approvalMappingService.GetAllTimesheetApprovalHistoriesAsync();
            return Ok(entities);
        }

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchAsync([FromBody] DbRequest request)
        {
            var entities = await _approvalMappingService.SearchTimesheetApprovalHistoriesAsync(request);
            return Ok(entities);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] TimesheetApprovalHistoryCreateDto createEntity)
        {
            var createdEntity = await _approvalMappingService.CreateTimesheetApprovalHistoryAsync(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] TimesheetApprovalHistoryUpdateDto updateEntity)
        {
            var updatedEntity = await _approvalMappingService.UpdateTimesheetApprovalHistoryAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var deletedEntity = await _approvalMappingService.DeleteTimesheetApprovalHistoryAsync(id);
            return Ok(deletedEntity);
        }
    }
}

using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Timesheet.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Timesheet.Api.Controllers
{
    [ApiController]
    [Route("timesheet-dailies")]
    public class TimesheetDailyController : ControllerBase
    {
        private readonly ITimesheetDailyService _timesheetDailyService;

        public TimesheetDailyController(ITimesheetDailyService timesheetDailyService)
        {
            _timesheetDailyService = timesheetDailyService;
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var entry = await _timesheetDailyService.GetTimesheetDailyAsync(id);
            return Ok(entry);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest(query, page, pageSize);
            var entries = await _timesheetDailyService.GetTimesheetDailiesAsync(dbRequest);
            return Ok(entries);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] TimesheetDailyCreateDto createEntity)
        {
            var createdEntity = await _timesheetDailyService.CreateTimesheetDailyAsync(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] TimesheetDailyUpdateDto updateEntity)
        {
            var updatedEntity = await _timesheetDailyService.UpdateTimesheetDailyAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var deletedEntity = await _timesheetDailyService.DeleteTimesheetDailyAsync(id);
            return Ok(deletedEntity);
        }
    }
}

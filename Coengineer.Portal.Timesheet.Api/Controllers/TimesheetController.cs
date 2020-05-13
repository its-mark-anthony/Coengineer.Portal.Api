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
    [Route("timesheets")]
    public class TimesheetController : ControllerBase
    { 
        private readonly ITimesheetService _timesheetService;

        public TimesheetController(ITimesheetService timesheetService)
        {
            _timesheetService = timesheetService;
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var timesheet = await _timesheetService.GetTimesheetAsync(id);
            return Ok(timesheet);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest(query, page, pageSize);
            var timesheets = await _timesheetService.GetTimesheetsAsync(dbRequest);
            return Ok(timesheets);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] TimesheetCreateDto createEntity)
        {
            var createdEntity = await _timesheetService.CreateTimesheetAsync(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] TimesheetUpdateDto updateEntity)
        {
            var updatedEntity = await _timesheetService.UpdateTimesheetAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var deletedEntity = await _timesheetService.DeleteTimesheetAsync(id);
            return Ok(deletedEntity);
        }

        [HttpPost]
        [Route("save")]
        public async Task<IActionResult> SaveAsync([FromBody] TimesheetProcessEntryDto dto)
        {
            var entity = await _timesheetService.SaveTimesheetAsync(dto);
            return Ok(entity);
        }

        [HttpPost]
        [Route("{id}/submit")]
        public async Task<IActionResult> SubmitAsync(Guid id)
        {
            var entity = await _timesheetService.SubmitTimesheetAsync(id);
            return Ok(entity);
        }

        [HttpPost]
        [Route("{id}/reopen")]
        public async Task<IActionResult> ReopenAsync(Guid id, string comment)
        {
            var entity = await _timesheetService.ReopenTimesheetAsync(id, comment);
            return Ok(entity);
        }
    }
}

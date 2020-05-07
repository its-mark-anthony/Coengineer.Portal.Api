using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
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
        [Route("range")]
        public async Task<IActionResult> GetByRange(string dateFrom, string dateTo)
        {
            var timesheet = await _timesheetService.GetTimesheetByRangeAsync(dateFrom, dateTo);
            return Ok(timesheet);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var timesheets = await _timesheetService.GetTimesheetsAsync();
            return Ok(timesheets);
        }

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchAsync([FromBody] DbRequest request)
        {
            var timesheets = await _timesheetService.SearchTimesheetsAsync(request);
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
            var entity = await _timesheetService.SaveTimesshetAsync(dto);
            return Ok(entity);
        }
    }
}

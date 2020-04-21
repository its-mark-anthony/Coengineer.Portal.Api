using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Timesheet.Api.Controllers
{
    [ApiController]
    [Route("timesheet-entries")]
    public class TimesheetEntryController : ControllerBase
    {
        private readonly ITimesheetEntryService _timesheetEntryService;

        public TimesheetEntryController(ITimesheetEntryService timesheetEntryService)
        {
            _timesheetEntryService = timesheetEntryService;
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var entity = await _timesheetEntryService.GetTimesheetEntryAsync(id);
            return Ok(entity);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var entities = await _timesheetEntryService.GetTimesheetEntriesAsync();
            return Ok(entities);
        }

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchAsync([FromBody] DbRequest request)
        {
            var entities = await _timesheetEntryService.SearchTimesheetEntriesAsync(request);
            return Ok(entities);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] TimesheetEntryCreateDto createEntity)
        {
            var createdEntity = await _timesheetEntryService.CreateTimesheetEntryAsync(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] TimesheetEntryUpdateDto updateEntity)
        {
            var updatedEntity = await _timesheetEntryService.UpdateTimesheetEntryAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var deletedEntity = await _timesheetEntryService.DeleteTimesheetEntryAsync(id);
            return Ok(deletedEntity);
        }
    }
}

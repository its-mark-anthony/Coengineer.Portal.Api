using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.Service;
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
        public async Task<IActionResult> Get([FromBody] Guid id)
        {
            var entity = await _timesheetEntryService.GetTimesheetEntry(id);
            return Ok(entity);
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromBody] DbRequest request)
        {
            var entities = await _timesheetEntryService.GetTimesheetEntries(request);
            return Ok(entities);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TimesheetEntryCreateDto createEntity)
        {
            var createdEntity = await _timesheetEntryService.CreateTimesheetEntry(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update([FromBody] Guid id, [FromBody] TimesheetEntryUpdateDto updateEntity)
        {
            var updatedEntity = await _timesheetEntryService.UpdateTimesheetEntry(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete([FromBody] Guid id)
        {
            var deletedEntity = await _timesheetEntryService.DeleteTimesheetEntry(id);
            return Ok(deletedEntity);
        }
    }
}

using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.Service;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Timesheet.Api.Controllers
{
    public class TimesheetEntryController : ControllerBase
    {
        private readonly ITimesheetEntryService _timesheetEntrySvc;

        public TimesheetEntryController(ITimesheetEntryService timesheetEntrySvc)
        {
            _timesheetEntrySvc = timesheetEntrySvc;
        }

        [HttpGet]
        [Route("api/timesheetentry/get/{id}")]
        public async Task<IActionResult> Get([FromBody] Guid id)
        {
            var entity = await _timesheetEntrySvc.GetTimesheetEntry(id);
            return Ok(entity);
        }

        [HttpGet]
        [Route("api/timesheetentry/get")]
        public async Task<IActionResult> Get([FromBody] DbRequest request)
        {
            var entities = await _timesheetEntrySvc.GetTimesheetEntries(request);
            return Ok(entities);
        }

        [HttpPost]
        [Route("api/timesheetentry/create")]
        public async Task<IActionResult> Create([FromBody] TimesheetEntryCreateDto createEntity)
        {
            var createdEntity = await _timesheetEntrySvc.CreateTimesheetEntry(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("api/timesheetentry/update/{id}")]
        public async Task<IActionResult> Update([FromBody] Guid id, [FromBody] TimesheetEntryUpdateDto updateEntity)
        {
            var updatedEntity = await _timesheetEntrySvc.UpdateTimesheetEntry(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpPatch]
        [Route("api/timesheetentry/delete/{id}")]
        public async Task<IActionResult> Delete([FromBody] Guid id)
        {
            var deletedEntity = await _timesheetEntrySvc.DeleteTimesheetEntry(id);
            return Ok(deletedEntity);
        }
    }
}

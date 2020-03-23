using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.Service;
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
        public async Task<IActionResult> Get([FromBody] Guid timesheetId)
        {
            var timesheet = await _timesheetService.GetTimesheet(timesheetId);
            return Ok(timesheet);
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromBody] DbRequest request)
        {
            var timesheets = await _timesheetService.GetTimesheets(request);
            return Ok(timesheets);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TimesheetCreateDto createEntity)
        {
            var createdEntity = await _timesheetService.CreateTimesheet(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update([FromBody] Guid id, [FromBody] TimesheetUpdateDto updateEntity)
        {
            var updatedEntity = await _timesheetService.UpdateTimesheet(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete([FromBody] Guid id)
        {
            var deletedEntity = await _timesheetService.DeleteTimesheet(id);
            return Ok(deletedEntity);
        }
    }
}

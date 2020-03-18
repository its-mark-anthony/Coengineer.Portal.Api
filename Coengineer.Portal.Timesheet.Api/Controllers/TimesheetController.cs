using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.Service;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Timesheet.Api.Controllers
{
    public class TimesheetController : ControllerBase
    { 
        ITimesheetService _timesheetSvc;

        public TimesheetController(ITimesheetService timesheetSvc)
        {
            _timesheetSvc = timesheetSvc;
        }

        [HttpGet]
        [Route("api/timesheet/get/{id}")]
        public async Task<IActionResult> Get([FromBody] Guid timesheetId)
        {
            var timesheet = await _timesheetSvc.GetTimesheet(timesheetId);
            return Ok(timesheet);
        }

        [HttpGet]
        [Route("api/timesheet/get")]
        public async Task<IActionResult> Get([FromBody] DbRequest request)
        {
            var timesheets = await _timesheetSvc.GetTimesheets(request);
            return Ok(timesheets);
        }

        [HttpPost]
        [Route("api/timesheet/create")]
        public async Task<IActionResult> Create([FromBody] TimesheetCreateDto createEntity)
        {
            var createdEntity = await _timesheetSvc.CreateTimesheet(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("api/timesheet/update/{id}")]
        public async Task<IActionResult> Update([FromBody] Guid id, [FromBody] TimesheetUpdateDto updateEntity)
        {
            var updatedEntity = await _timesheetSvc.UpdateTimesheet(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpPatch]
        [Route("api/timesheet/delete/{id}")]
        public async Task<IActionResult> Delete([FromBody] Guid id)
        {
            var deletedEntity = await _timesheetSvc.DeleteTimesheet(id);
            return Ok(deletedEntity);
        }
    }
}

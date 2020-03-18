using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.Service;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Timesheet.Api.Controllers
{
    public class TimesheetDailyController : ControllerBase
    {
        private readonly ITimesheetDailyService _timesheetDailySvc;

        public TimesheetDailyController(ITimesheetDailyService timesheetDailySvc)
        {
            _timesheetDailySvc = timesheetDailySvc;
        }

        [HttpGet]
        [Route("api/timesheetdaily/get/{id}")]
        public async Task<IActionResult> Get([FromBody] Guid id)
        {
            var entry = await _timesheetDailySvc.GetTimesheetDaily(id);
            return Ok(entry);
        }

        [HttpGet]
        [Route("api/timesheetdaily/get")]
        public async Task<IActionResult> GetAll([FromBody] DbRequest request)
        {
            var entries = await _timesheetDailySvc.GetTimesheetDailies(request);
            return Ok(entries);
        }

        [HttpPost]
        [Route("api/timesheetdaily/create")]
        public async Task<IActionResult> Create([FromBody] TimesheetDailyCreateDto createEntity)
        {
            var createdEntity = await _timesheetDailySvc.CreateTimesheetDaily(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("api/timesheetdaily/update/{id}")]
        public async Task<IActionResult> Update([FromBody] Guid id, [FromBody] TimesheetDailyUpdateDto updateEntity)
        {
            var updatedEntity = await _timesheetDailySvc.UpdateTimesheetDaily(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpPatch]
        [Route("api/timesheetdaily/delete/{id}")]
        public async Task<IActionResult> Delete([FromBody] Guid id)
        {
            var deletedEntity = await _timesheetDailySvc.DeleteTimesheetDaily(id);
            return Ok(deletedEntity);
        }
    }
}

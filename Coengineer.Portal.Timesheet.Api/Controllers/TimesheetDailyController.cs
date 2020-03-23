using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.Service;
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
        public async Task<IActionResult> Get([FromBody] Guid id)
        {
            var entry = await _timesheetDailyService.GetTimesheetDaily(id);
            return Ok(entry);
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromBody] DbRequest request)
        {
            var entries = await _timesheetDailyService.GetTimesheetDailies(request);
            return Ok(entries);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TimesheetDailyCreateDto createEntity)
        {
            var createdEntity = await _timesheetDailyService.CreateTimesheetDaily(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update([FromBody] Guid id, [FromBody] TimesheetDailyUpdateDto updateEntity)
        {
            var updatedEntity = await _timesheetDailyService.UpdateTimesheetDaily(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete([FromBody] Guid id)
        {
            var deletedEntity = await _timesheetDailyService.DeleteTimesheetDaily(id);
            return Ok(deletedEntity);
        }
    }
}

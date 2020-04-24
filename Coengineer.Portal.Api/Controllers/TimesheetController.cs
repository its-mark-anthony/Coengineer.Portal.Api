using System.Threading.Tasks;
using Coengineer.Portal.ApiClient;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Api.Controllers
{
    [ApiController]
    [Route("timesheets")]
    public class TimesheetController : Controller
    {
        private readonly IApiTimesheetService _timesheetService;

        public TimesheetController(IApiTimesheetService timesheetService)
        {
            _timesheetService = timesheetService;
        }

        [HttpGet]
        [Route("getalltimesheetrecords")]
        public async Task<IActionResult> GetAllTimesheetRecordsAsync()
        {
            var response = await _timesheetService.GetTimesheetRecordsAsync();
            return Ok(response);
        }
    }
}
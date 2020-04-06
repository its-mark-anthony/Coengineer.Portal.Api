using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Coengineer.Portal.Service;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Api.Controllers
{
    [ApiController]
    [Route("timesheets")]
    public class TimesheetController : Controller
    {
        private readonly ITimesheetService _timesheetService;

        public TimesheetController(ITimesheetService timesheetService)
        {
            _timesheetService = timesheetService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var xx = await _timesheetService.GetTimesheets();

            return View();
        }
    }
}
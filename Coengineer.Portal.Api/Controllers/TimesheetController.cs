using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Api.Controllers
{
    [ApiController]
    [Route("timesheets")]
    public class TimesheetController : Controller
    {
        public TimesheetController()
        {

        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return View();
        }
    }
}
using System;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.EngineeringDb.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.EngineeringDb.Api.Controllers
{
    [Authorize]
    [ApiController]
    public class IoListController : ControllerBase
    {
        private readonly IIoListService _ioListService;

        public IoListController(
            IIoListService ioListService
            )
        {
            _ioListService = ioListService;
        }

        [HttpGet]
        [Route("io-list")]
        public async Task<IActionResult> GetIoListAsync([FromQuery] IoListCriteriaDto criteria)
        {
            var response = await _ioListService.GetIoListAsync(criteria);
            return Ok(response);
        }
    }
}

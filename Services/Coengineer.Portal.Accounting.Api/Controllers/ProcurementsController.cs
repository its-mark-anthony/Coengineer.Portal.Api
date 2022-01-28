using System;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Accounting.Domain;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Accounting.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteProcurements)]
    public class ProcurementsController : ControllerBase
    {
        private readonly IProcurementService _procurementService;

        public ProcurementsController(
            IProcurementService procurementService
            )
        {
            _procurementService = procurementService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync([FromQuery] ProcurementsCriteria criteria)
        {
            var request = new Request<ProcurementsCriteria>(criteria);
            var response = await _procurementService.GetProcurementsAsync(request);
            return Ok(response);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var response = await _procurementService.GetProcurementAsync(id);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] ProcurementCreateDto payload)
        {
            var response = await _procurementService.CreateProcurementAsync(payload);
            return Ok(response);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> CreateAsync(Guid id, [FromBody] ProcurementCreateDto payload)
        {
            var response = await _procurementService.UpdateProcurementAsync(id, payload);
            return Ok(response);
        }
    }
}

using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    public class VendorsController : ControllerBase
    { 
        private readonly IVendorService _vendorService;

        public VendorsController(IVendorService vendorService)
        { 
            _vendorService = vendorService;
        }

        [HttpGet]
        [Route("vendors")]
        public async Task<IActionResult> GetVendorsAsync([FromQuery] VendorCriteriaDto criteria)
            => Ok(await _vendorService.GetVendorsAsync(criteria));

        [HttpGet]
        [Route("vendors/{id}")]
        public async Task<IActionResult> GetVendorAsync(Guid id)
            => Ok(await _vendorService.GetVendorAsync(id));

        [HttpPatch]
        [Route("vendors/{id}")]
        public async Task<IActionResult> PatchAsync(
            Guid id,
            [FromBody] VendorPatchDto payload)
        {
            var response = await _vendorService.PatchVendorAsync(id, payload);
            return Ok(response);
        }
    }
}

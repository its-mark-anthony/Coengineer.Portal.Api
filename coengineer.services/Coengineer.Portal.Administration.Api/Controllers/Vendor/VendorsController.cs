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

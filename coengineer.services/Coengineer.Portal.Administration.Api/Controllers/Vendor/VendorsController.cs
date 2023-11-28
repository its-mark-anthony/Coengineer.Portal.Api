using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    /// <summary>
    /// Vendor controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class VendorsController : ControllerBase
    { 
        private readonly IVendorService _vendorService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="vendorService">Vendors Service</param>
        public VendorsController(IVendorService vendorService)
        { 
            _vendorService = vendorService;
        }

        /// <summary>
        /// Get the list of vendors
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("vendors")]
        [AuthorizePermission(PermissionCode.VendorView)]
        [ProducesResponseType(typeof(Response<List<VendorDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetVendorsAsync([FromQuery] VendorCriteriaDto criteria)
            => Ok(await _vendorService.GetVendorsAsync(criteria));

        /// <summary>
        /// Gets the vendor details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("vendors/{id}")]
        [AuthorizePermission(PermissionCode.VendorView)]
        [ProducesResponseType(typeof(Response<VendorDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetVendorAsync(Guid id)
            => Ok(await _vendorService.GetVendorAsync(id));

        /// <summary>
        /// Patches the Vendor by id
        /// </summary>
        /// <param name="id">Id of the target entity to be patched.</param>
        /// <param name="payload">Payload to patched the entity.</param>
        [HttpPatch]
        [Route("vendors/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.VendorEdit)]
        public async Task<IActionResult> PatchAsync(Guid id, [FromBody] VendorPatchDto payload)
            => Ok(await _vendorService.PatchVendorAsync(id, payload));

        /// <summary>
        /// Create vendor
        /// </summary>
        /// <param name="payload">Payload to patched the entity.</param>
        [HttpPost]
        [Route("vendors")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.VendorEdit)]
        public async Task<IActionResult> CreateAsync([FromBody] VendorCreateDto payload)
            => Ok(await _vendorService.CreateVendorAsync(payload));
    }
}

using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Vendor controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class VendorsController : ApiControllerBase
    {
        private readonly IApiVendorService _apiVendorService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiVendorService">API Vendors Service</param>
        public VendorsController(
            IMapper mapper,
            ILogger<VendorsController> logger,
            IApiVendorService apiVendorService)
                : base(logger, mapper)
        {
            _apiVendorService = apiVendorService;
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
            => ApiResponse(await _apiVendorService.GetVendorsAsync(criteria));

        /// <summary>
        /// Gets the vendor details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("vendors/{id}")]
        [AuthorizePermission(PermissionCode.VendorView)]
        [ProducesResponseType(typeof(Response<VendorDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetVendorAsync(Guid id)
            => ApiResponse(await _apiVendorService.GetVendorAsync(id));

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
        public async Task<IActionResult> PatchAsync(
            Guid id,
            [FromBody] VendorPatchDto payload)
        {
            var response = await _apiVendorService.PatchVendorAsync(id, payload);
            return ApiResponse(response);
        }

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
            => ApiResponse(await _apiVendorService.CreateVendorAsync(payload));
    }
}

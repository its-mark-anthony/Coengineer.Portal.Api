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
    /// Engineering DB (Asset) Controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class DeviceTypesController : ApiControllerBase
    {
        private readonly IApiDeviceTypeService _apiDeviceTypeService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiDeviceTypeService">API Device Types Service</param>
        public DeviceTypesController(
            IMapper mapper,
            ILogger<AssetsController> logger,
            IApiDeviceTypeService apiDeviceTypeService)
            : base(logger, mapper)
        {
            _apiDeviceTypeService = apiDeviceTypeService;
        }

        /// <summary>
        /// Gets the list of device types
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("engineeringdb/device-types")]
        [ProducesResponseType(typeof(Response<List<DeviceTypeDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.EngineeringDbDeviceTypeEdit)]
        public async Task<IActionResult> GetDeviceTypesAsync(
            [FromQuery] DeviceTypeCriteriaDto criteria)
        {
            var response = await _apiDeviceTypeService.GetDeviceTypesAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the Asset information by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("engineeringdb/device-types/{id}")]
        [ProducesResponseType(typeof(Response<DeviceTypeDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<DeviceTypeDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.EngineeringDbDeviceTypeEdit)]
        public async Task<IActionResult> GetDeviceTypeAsync(Guid id)
        {
            var response = await _apiDeviceTypeService.GetDeviceTypeAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of device type ios
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("engineeringdb/device-types/{id}/ios")]
        [ProducesResponseType(typeof(Response<List<DeviceTypeIoDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.EngineeringDbDeviceTypeEdit)]
        public async Task<IActionResult> GetDeviceTypeIosAsync(
            Guid id,
            [FromQuery] DeviceTypeIoCriteriaDto criteria)
        {
            var response = await _apiDeviceTypeService.GetDeviceTypeIosAsync(id, criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Patches the Device Type Io by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPatch]
        [Route("device-types/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbDeviceTypeEdit)]
        public async Task<IActionResult> PatchDeviceTypeIoAsync(
            Guid id,
            [FromBody] DeviceTypeIoPatchDto payload)
        {
            var response = await _apiDeviceTypeService.PatchDeviceTypeIoAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the Device Type Io
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("device-types/{id}/ios")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbDeviceTypeEdit)]
        public async Task<IActionResult> CreateDeviceTypeIoAsync(
            Guid id, [FromBody] DeviceTypeIoSaveDto payload)
        {
            var response = await _apiDeviceTypeService.CreateDeviceTypeIoAsync(id, payload);
            return ApiResponse(response);
        }
    }
}

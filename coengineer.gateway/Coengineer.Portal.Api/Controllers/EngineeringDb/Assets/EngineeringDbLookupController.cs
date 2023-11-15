using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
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
    public class EngineeringDbLookupController : ApiControllerBase
    {
        private readonly IApiEngineeringDbLookupService _engineeringDbLookupService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="engineeringDbLookupService">API Engineering DB Lookup Service</param>
        public EngineeringDbLookupController(
            IMapper mapper,
            ILogger<EngineeringDbLookupController> logger,
            IApiEngineeringDbLookupService engineeringDbLookupService)
            : base(logger, mapper)
        {
            _engineeringDbLookupService = engineeringDbLookupService;
        }

        /// <summary>
        /// Gets the list of Asset options
        /// </summary>
        [HttpGet]
        [Route("engineeringdb/lookup/assets")]
        [ProducesResponseType(typeof(Response<List<DeviceDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetView)]
        public async Task<IActionResult> GetAssetsAsync()
        {
            var response = await _engineeringDbLookupService.GetAssetsAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Model options
        /// </summary>
        [HttpGet]
        [Route("engineeringdb/lookup/models")]
        [ProducesResponseType(typeof(Response<List<DeviceModelDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetView)]
        public async Task<IActionResult> GetDeviceModelsAsync()
        {
            var response = await _engineeringDbLookupService.GetDeviceModelsAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Tag options
        /// </summary>
        [HttpGet]
        [Route("engineeringdb/lookup/tags")]
        [ProducesResponseType(typeof(Response<List<TagDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetView)]
        public async Task<IActionResult> GetTagsAsync()
        {
            var response = await _engineeringDbLookupService.GetTagsAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Device Type options
        /// </summary>
        [HttpGet]
        [Route("engineeringdb/lookup/types")]
        [ProducesResponseType(typeof(Response<List<DeviceModelDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetView)]
        public async Task<IActionResult> GetDeviceTypesAsync()
        {
            var response = await _engineeringDbLookupService.GetDeviceTypesAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Junction Box Number options
        /// </summary>
        [HttpGet]
        [Route("engineeringdb/lookup/junctions")]
        [ProducesResponseType(typeof(Response<List<DeviceModelDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetView)]
        public async Task<IActionResult> GetJunctionBoxNumbersAsync()
        {
            var response = await _engineeringDbLookupService.GetJunctionBoxNumbersAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Manufacturers options
        /// </summary>
        [HttpGet]
        [Route("engineeringdb/lookup/manufacturers")]
        [ProducesResponseType(typeof(Response<List<DeviceModelDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetView)]
        public async Task<IActionResult> GetManufacturersAsync()
        {
            var response = await _engineeringDbLookupService.GetManufacturersAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Reference Documents options
        /// </summary>
        [HttpGet]
        [Route("engineeringdb/lookup/documents")]
        [ProducesResponseType(typeof(Response<List<DeviceModelDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetView)]
        public async Task<IActionResult> GetReferenceDocumentsAsync(
            [FromQuery] ReferenceDocumentCriteriaDto criteria)
        {
            var response = await _engineeringDbLookupService.GetReferenceDocumentsAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Reference Document Type options
        /// </summary>
        [HttpGet]
        [Route("engineeringdb/lookup/document-types")]
        [ProducesResponseType(typeof(Response<List<DeviceModelDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetView)]
        public async Task<IActionResult> GetReferenceDocumentTypesAsync()
        {
            var response = await _engineeringDbLookupService.GetReferenceDocumentTypesAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Service Zone options
        /// </summary>
        [HttpGet]
        [Route("engineeringdb/lookup/zones")]
        [ProducesResponseType(typeof(Response<List<DeviceModelDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetView)]
        public async Task<IActionResult> GetServiceZonesAsync()
        {
            var response = await _engineeringDbLookupService.GetServiceZonesAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Skid Number options
        /// </summary>
        [HttpGet]
        [Route("engineeringdb/lookup/skids")]
        [ProducesResponseType(typeof(Response<List<DeviceModelDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetView)]
        public async Task<IActionResult> GetSkidNumbersAsync()
        {
            var response = await _engineeringDbLookupService.GetSkidNumbersAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Stand Number options
        /// </summary>
        [HttpGet]
        [Route("engineeringdb/lookup/stands")]
        [ProducesResponseType(typeof(Response<List<DeviceModelDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetView)]
        public async Task<IActionResult> GetStandNumbersAsync()
        {
            var response = await _engineeringDbLookupService.GetStandNumbersAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Subsystem Code options
        /// </summary>
        [HttpGet]
        [Route("engineeringdb/lookup/subsystems")]
        [ProducesResponseType(typeof(Response<List<DeviceModelDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetView)]
        public async Task<IActionResult> GetSubsystemCodesAsync(
            [FromQuery] SubsystemCriteriaDto criteria)
        {
            var response = await _engineeringDbLookupService.GetSubsystemCodesAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of System Code options
        /// </summary>
        [HttpGet]
        [Route("engineeringdb/lookup/systems")]
        [ProducesResponseType(typeof(Response<List<DeviceModelDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetView)]
        public async Task<IActionResult> GetSystemCodesAsync()
        {
            var response = await _engineeringDbLookupService.GetSystemCodesAsync();
            return ApiResponse(response);
        }
    }
}

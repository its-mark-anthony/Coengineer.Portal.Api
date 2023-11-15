using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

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
    public class AssetsController : ApiControllerBase
    {
        private readonly IApiAssetService _apiAssetService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiAssetService">API Assets Service</param>
        public AssetsController(
            IMapper mapper,
            ILogger<AssetsController> logger,
            IApiAssetService apiAssetService)
            : base(logger, mapper)
        {
            _apiAssetService = apiAssetService;
        }

        /// <summary>
        /// Gets the list of assets
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("assets")]
        [ProducesResponseType(typeof(Response<List<DeviceDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetView)]
        public async Task<IActionResult> GetAssetsAsync(
            [FromQuery] AssetCriteriaDto criteria)
        {
            var response = await _apiAssetService.GetAssetsAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the Asset information by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("assets/{id}")]
        [ProducesResponseType(typeof(Response<DeviceDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<DeviceDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetView)]
        public async Task<IActionResult> GetAssetAsync(Guid id)
        {
            var response = await _apiAssetService.GetAssetAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the Assets
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("assets")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetEdit)]
        public async Task<IActionResult> CreateAssetAsync([FromBody] AssetCreateDto payload)
        {
            var response = await _apiAssetService.CreateAssetAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the Asset by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPut]
        [Route("assets/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetEdit)]
        public async Task<IActionResult> UpdateAssetAsync(
            Guid id,
            [FromBody] AssetUpdateDto payload)
        {
            var response = await _apiAssetService.UpdateAssetAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Patches the Asset by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPatch]
        [Route("assets/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetEdit)]
        public async Task<IActionResult> PatchAssetAsync(
            Guid id,
            [FromBody] AssetPatchDto payload)
        {
            var response = await _apiAssetService.PatchAssetAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the Asset Reference Document
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("assets/{id}/documents")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetEdit)]
        public async Task<IActionResult> CreateAssetReferenceDocumentAsync(
            Guid id,
            [FromBody] DeviceReferenceDocumentSaveDto payload)
        {
            var response = await _apiAssetService.CreateAssetReferenceDocumentAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates Tag
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("assets/tag")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetEdit)]
        public async Task<IActionResult> CreateTagAsync([FromBody] TagSaveDto payload)
        {
            var response = await _apiAssetService.CreateTagAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates Device Type
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("assets/type")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetEdit)]
        public async Task<IActionResult> CreateDeviceTypeAsync([FromBody] DeviceTypeSaveDto payload)
        {
            var response = await _apiAssetService.CreateDeviceTypeAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the Device Type Io
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("assets/type/{id}/ios")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetEdit)]
        public async Task<IActionResult> CreateDeviceTypeIoAsync(
            Guid id, [FromBody] DeviceTypeIoSaveDto payload)
        {
            var response = await _apiAssetService.CreateDeviceTypeIoAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates Device Model
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("assets/model")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetEdit)]
        public async Task<IActionResult> CreateDeviceModelAsync([FromBody] DeviceModelSaveDto payload)
        {
            var response = await _apiAssetService.CreateDeviceModelAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates Manufacturer
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("assets/manufacturer")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetEdit)]
        public async Task<IActionResult> CreateManufacturerAsync([FromBody] ManufacturerSaveDto payload)
        {
            var response = await _apiAssetService.CreateManufacturerAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates Junction Box Number
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("assets/junction")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetEdit)]
        public async Task<IActionResult> CreateJunctionBoxNumberAsync([FromBody] JunctionBoxNumberSaveDto payload)
        {
            var response = await _apiAssetService.CreateJunctionBoxNumberAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates Reference Document
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("assets/document")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetEdit)]
        public async Task<IActionResult> CreateReferenceDocumentAsync([FromBody] ReferenceDocumentSaveDto payload)
        {
            var response = await _apiAssetService.CreateReferenceDocumentAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates Reference Document Type
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("assets/document-type")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetEdit)]
        public async Task<IActionResult> CreateReferenceDocumentTypeAsync([FromBody] ReferenceDocumentTypeSaveDto payload)
        {
            var response = await _apiAssetService.CreateReferenceDocumentTypeAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates Service Zone
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("assets/zone")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetEdit)]
        public async Task<IActionResult> CreateServiceZoneAsync([FromBody] ServiceZoneSaveDto payload)
        {
            var response = await _apiAssetService.CreateServiceZoneAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates Skid Number
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("assets/skid")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetEdit)]
        public async Task<IActionResult> CreateSkidNumberAsync([FromBody] SkidNumberSaveDto payload)
        {
            var response = await _apiAssetService.CreateSkidNumberAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates Stand Number
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("assets/stand")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetEdit)]
        public async Task<IActionResult> CreateStandNumberAsync([FromBody] StandNumberSaveDto payload)
        {
            var response = await _apiAssetService.CreateStandNumberAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates Subsystem Code
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("assets/subsystem")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetEdit)]
        public async Task<IActionResult> CreateSubsystemCodeAsync([FromBody] SubsystemCodeSaveDto payload)
        {
            var response = await _apiAssetService.CreateSubsystemCodeAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates System Code
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("assets/system")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetEdit)]
        public async Task<IActionResult> CreateSystemCodeAsync([FromBody] SystemCodeSaveDto payload)
        {
            var response = await _apiAssetService.CreateSystemCodeAsync(payload);
            return ApiResponse(response);
        }
    }
}

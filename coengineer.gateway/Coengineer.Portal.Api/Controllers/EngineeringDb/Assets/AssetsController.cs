using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.ApiClient;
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
        /// Creates the Asset Io
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("assets/{id}/ios")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetEdit)]
        public async Task<IActionResult> CreateAssetIoAsync(
            Guid id, [FromBody] DeviceIoSaveDto payload)
        {
            var response = await _apiAssetService.CreateAssetIoAsync(id, payload);
            return ApiResponse(response);
        }
    }
}

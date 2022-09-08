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
    public class AssetsController : ControllerBase
    {
        private readonly IAssetService _assetsService;

        public AssetsController(
            IAssetService assetsService
            )
        {
            _assetsService = assetsService;
        }

        [HttpGet]
        [Route("assets")]
        public async Task<IActionResult> GetAssetsAsync([FromQuery] AssetCriteriaDto criteria)
        {
            var response = await _assetsService.GetAssetsAsync(criteria);
            return Ok(response);
        }

        [HttpGet]
        [Route("assets/{id}")]
        public async Task<IActionResult> GetAssetAsync(Guid id)
        {
            var response = await _assetsService.GetAssetAsync(id);
            return Ok(response);
        }

        [HttpPost]
        [Route("assets")]
        public async Task<IActionResult> CreateAssetAsync([FromBody] AssetCreateDto payload)
        {
            var response = await _assetsService.CreateAssetAsync(payload);
            return Ok(response);
        }

        [HttpPut]
        [Route("assets/{id}")]
        public async Task<IActionResult> UpdateAssetAsync(
            Guid id,
            [FromBody] AssetUpdateDto payload)
        {
            var response = await _assetsService.UpdateAssetAsync(id, payload);
            return Ok(response);
        }

        [HttpPatch]
        [Route("assets/{id}")]
        public async Task<IActionResult> PatchAssetAsync(
            Guid id,
            [FromBody] AssetPatchDto payload)
        {
            var response = await _assetsService.PatchAssetAsync(id, payload);
            return Ok(response);
        }

        [HttpPost]
        [Route("assets/{id}/documents")]
        public async Task<IActionResult> CreateAssetReferenceDocumentAsync(
            Guid id,
            [FromBody] DeviceReferenceDocumentSaveDto payload)
        {
            var response = await _assetsService.CreateAssetReferenceDocumentAsync(id, payload);
            return Ok(response);
        }

        [HttpPost]
        [Route("assets/tag")]
        public async Task<IActionResult> CreateTagAsync([FromBody] TagSaveDto payload)
        {
            var response = await _assetsService.CreateTagAsync(payload);
            return Ok(response);
        }

        [HttpPost]
        [Route("assets/type")]
        public async Task<IActionResult> CreateDeviceTypeAsync([FromBody] DeviceTypeSaveDto payload)
        {
            var response = await _assetsService.CreateDeviceTypeAsync(payload);
            return Ok(response);
        }

        [HttpPost]
        [Route("assets/type/{id}/ios")]
        public async Task<IActionResult> CreateDeviceTypeIoAsync(
            Guid id, [FromBody] DeviceTypeIoSaveDto payload)
        {
            var response = await _assetsService.CreateDeviceTypeIoAsync(id, payload);
            return Ok(response);
        }

        [HttpPost]
        [Route("assets/model")]
        public async Task<IActionResult> CreateDeviceModelAsync([FromBody] DeviceModelSaveDto payload)
        {
            var response = await _assetsService.CreateDeviceModelAsync(payload);
            return Ok(response);
        }

        [HttpPost]
        [Route("assets/manufacturer")]
        public async Task<IActionResult> CreateManufacturerAsync([FromBody] ManufacturerSaveDto payload)
        {
            var response = await _assetsService.CreateManufacturerAsync(payload);
            return Ok(response);
        }

        [HttpPost]
        [Route("assets/junction")]
        public async Task<IActionResult> CreateJunctionBoxNumberAsync([FromBody] JunctionBoxNumberSaveDto payload)
        {
            var response = await _assetsService.CreateJunctionBoxNumberAsync(payload);
            return Ok(response);
        }

        [HttpPost]
        [Route("assets/document")]
        public async Task<IActionResult> CreateReferenceDocumentAsync([FromBody] ReferenceDocumentSaveDto payload)
        {
            var response = await _assetsService.CreateReferenceDocumentAsync(payload);
            return Ok(response);
        }

        [HttpPost]
        [Route("assets/document-type")]
        public async Task<IActionResult> CreateReferenceDocumentTypeAsync([FromBody] ReferenceDocumentTypeSaveDto payload)
        {
            var response = await _assetsService.CreateReferenceDocumentTypeAsync(payload);
            return Ok(response);
        }

        [HttpPost]
        [Route("assets/zone")]
        public async Task<IActionResult> CreateServiceZoneAsync([FromBody] ServiceZoneSaveDto payload)
        {
            var response = await _assetsService.CreateServiceZoneAsync(payload);
            return Ok(response);
        }

        [HttpPost]
        [Route("assets/skid")]
        public async Task<IActionResult> CreateSkidNumberAsync([FromBody] SkidNumberSaveDto payload)
        {
            var response = await _assetsService.CreateSkidNumberAsync(payload);
            return Ok(response);
        }

        [HttpPost]
        [Route("assets/stand")]
        public async Task<IActionResult> CreateStandNumberAsync([FromBody] StandNumberSaveDto payload)
        {
            var response = await _assetsService.CreateStandNumberAsync(payload);
            return Ok(response);
        }

        [HttpPost]
        [Route("assets/subsystem")]
        public async Task<IActionResult> CreateSubsystemCodeAsync([FromBody] SubsystemCodeSaveDto payload)
        {
            var response = await _assetsService.CreateSubsystemCodeAsync(payload);
            return Ok(response);
        }

        [HttpPost]
        [Route("assets/system")]
        public async Task<IActionResult> CreateSystemCodeAsync([FromBody] SystemCodeSaveDto payload)
        {
            var response = await _assetsService.CreateSystemCodeAsync(payload);
            return Ok(response);
        }
    }
}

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
        [Route("assets/{id}/ios")]
        public async Task<IActionResult> CreateAssetIoAsync(
            Guid id, [FromBody] DeviceIoSaveDto payload)
        {
            var response = await _assetsService.CreateAssetIoAsync(id, payload);
            return Ok(response);
        }
    }
}

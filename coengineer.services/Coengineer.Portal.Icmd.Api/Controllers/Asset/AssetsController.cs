using System;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Icmd.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Icmd.Api.Controllers
{
    [Authorize]
    [ApiController]
    public class AssetsController : ControllerBase
    {
        private readonly IAssetsService _assetsService;

        public AssetsController(
            IAssetsService assetsService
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
        public async Task<IActionResult> CreateAssetAsync([FromBody] AssetsCreateDto payload)
        {
            var response = await _assetsService.CreateAssetAsync(payload);
            return Ok(response);
        }

        [HttpPut]
        [Route("assets/{id}")]
        public async Task<IActionResult> UpdateAssetAsync(
            Guid id,
            [FromBody] AssetsUpdateDto payload)
        {
            var response = await _assetsService.UpdateAssetAsync(id, payload);
            return Ok(response);
        }
    }
}

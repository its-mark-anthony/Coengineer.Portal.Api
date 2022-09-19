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
    public class DeviceTypesController : ControllerBase
    {
        private readonly IDeviceTypeService _deviceTypesService;

        public DeviceTypesController(
            IDeviceTypeService deviceTypesService
            )
        {
            _deviceTypesService = deviceTypesService;
        }

        [HttpGet]
        [Route("device-types")]
        public async Task<IActionResult> GetDeviceTypesAsync([FromQuery] DeviceTypeCriteriaDto criteria)
        {
            var response = await _deviceTypesService.GetDeviceTypesAsync(criteria);
            return Ok(response);
        }

        [HttpGet]
        [Route("device-types/{id}")]
        public async Task<IActionResult> GetDeviceTypeAsync(Guid id)
        {
            var response = await _deviceTypesService.GetDeviceTypeAsync(id);
            return Ok(response);
        }

        [HttpGet]
        [Route("device-types/{id}/ios")]
        public async Task<IActionResult> GetDeviceTypeIosAsync([FromQuery] DeviceTypeIoCriteriaDto criteria)
        {
            var response = await _deviceTypesService.GetDeviceTypeIosAsync(criteria);
            return Ok(response);
        }

        [HttpPatch]
        [Route("device-types/{id}")]
        public async Task<IActionResult> PatchAssetAsync(
            Guid id,
            [FromBody] DeviceTypeIoPatchDto payload)
        {
            var response = await _deviceTypesService.PatchDeviceTypeIoAsync(id, payload);
            return Ok(response);
        }

        [HttpPost]
        [Route("device-types/{id}/ios")]
        public async Task<IActionResult> CreateDeviceTypeIoAsync(
            Guid id, [FromBody] DeviceTypeIoSaveDto payload)
        {
            var response = await _deviceTypesService.CreateDeviceTypeIoAsync(id, payload);
            return Ok(response);
        }
    }
}

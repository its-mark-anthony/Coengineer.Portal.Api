using System;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteProcurements)]
    public class ProcurementsController : ControllerBase
    {
        private readonly IProcurementService _procurementService;

        public ProcurementsController(
            IProcurementService procurementService
            )
        {
            _procurementService = procurementService;
        }

        [HttpGet]
        public async Task<IActionResult> GetProcurementsAsync([FromQuery] ProcurementsCriteria criteria)
        {
            var request = new Request<ProcurementsCriteria>(criteria);
            var response = await _procurementService.GetProcurementsAsync(request);
            return Ok(response);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetProcurementAsync(Guid id)
        {
            var response = await _procurementService.GetProcurementAsync(id);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProcurementAsync([FromBody] ProcurementCreate payload)
        {
            var response = await _procurementService.CreateProcurementAsync(payload);
            return Ok(response);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateProcurementAsync(
            Guid id,
            [FromBody] ProcurementUpdateDto payload)
        {
            var response = await _procurementService.UpdateProcurementAsync(id, payload);
            return Ok(response);
        }

        [HttpPost]
        [Route("{id}/clone")]
        public async Task<IActionResult> CloneProcurementAsync(
            Guid id,
            [FromBody] ProcurementCloneDto payload)
        {
            var response = await _procurementService.CloneProcurementAsync(id, payload);
            return Ok(response);
        }

        [HttpGet]
        [Route("{id}/items")]
        public async Task<IActionResult> GetProcurementItemsAsync(Guid id)
        {
            var response = await _procurementService.GetProcurementItemsAsync(id);
            return Ok(response);
        }

        [HttpGet]
        [Route("{id}/items/{itemId}")]
        public async Task<IActionResult> GetProcurementItemAsync(
            Guid id,
            Guid itemId)
        {
            var response = await _procurementService.GetProcurementItemAsync(id, itemId);
            return Ok(response);
        }

        [HttpPost]
        [Route("{id}/items")]
        public async Task<IActionResult> CreateProcurementItemAsync(
            Guid id,
            [FromBody] ProcurementItemCreateDto payload)
        {
            var response = await _procurementService.CreateProcurementItemAsync(id, payload);
            return Ok(response);
        }

        [HttpPut]
        [Route("{id}/items/{itemId}")]
        public async Task<IActionResult> UpdateProcurementItemAsync(
            Guid id,
            Guid itemId,
            [FromBody] ProcurementItemUpdateDto payload)
        {
            var response = await _procurementService.UpdateProcurementItemAsync(id, itemId, payload);
            return Ok(response);
        }

        [HttpDelete]
        [Route("{id}/items/{itemId}")]
        public async Task<IActionResult> DeleteProcurementItemAsync(
            Guid id,
            Guid itemId)
        {
            var response = await _procurementService.DeleteProcurementItemAsync(itemId);
            return Ok(response);
        }
    }
}

using System;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Coengineer.Portal.Shared;
using System.Net;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [Authorize]
    [ApiController]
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
        [Route("procurements")]
        public async Task<IActionResult> GetProcurementsAsync([FromQuery] ProcurementsCriteriaDto criteria)
        {
            var response = await _procurementService.GetProcurementsAsync(criteria);
            return Ok(response);
        }

        [HttpGet]
        [Route("procurements/{id}")]
        public async Task<IActionResult> GetProcurementAsync(Guid id)
        {
            var response = await _procurementService.GetProcurementAsync(id);
            return Ok(response);
        }

        [HttpPost]
        [Route("procurements")]
        public async Task<IActionResult> CreateProcurementAsync([FromBody] ProcurementCreateDto payload)
        {
            var response = await _procurementService.CreateProcurementAsync(payload);
            return Ok(response);
        }

        [HttpPut]
        [Route("procurements/{id}")]
        public async Task<IActionResult> UpdateProcurementAsync(
            Guid id,
            [FromBody] ProcurementUpdateDto payload)
        {
            var response = await _procurementService.UpdateProcurementAsync(id, payload);
            return Ok(response);
        }

        [HttpPatch]
        [Route("procurements/{id}")]
        public async Task<IActionResult> PatchProcurementAsync(
            Guid id,
            [FromBody] ProcurementPatchDto payload)
        {
            var response = await _procurementService.PatchProcurementAsync(id, payload);
            return Ok(response);
        }

        [HttpGet]
        [Route("procurements/{id}/clone")]
        public async Task<IActionResult> CloneProcurementAsync(
            Guid id)
        {
            var response = await _procurementService.CloneProcurementAsync(id);
            return Ok(response);
        }

        [HttpGet]
        [Route("procurements/{id}/lineItems")]
        public async Task<IActionResult> GetProcurementLineItemsAsync(Guid id)
        {
            var response = await _procurementService.GetProcurementLineItemsAsync(id);
            return Ok(response);
        }

        [HttpGet]
        [Route("procurements/{id}/lineItems/{lineItemId}")]
        public async Task<IActionResult> GetProcurementLineItemAsync(
            Guid id,
            Guid lineItemId)
        {
            var response = await _procurementService.GetProcurementLineItemAsync(id, lineItemId);
            return Ok(response);
        }

        [HttpPost]
        [Route("procurements/{id}/lineItems")]
        public async Task<IActionResult> CreateProcurementLineItemAsync(
            Guid id,
            [FromBody] ProcurementLineItemSaveDto payload)
        {
            var response = await _procurementService.CreateProcurementLineItemAsync(id, payload);
            return Ok(response);
        }

        [HttpPut]
        [Route("procurements/{id}/lineItems/{lineItemId}")]
        public async Task<IActionResult> UpdateProcurementLineItemAsync(
            Guid id,
            Guid lineItemId,
            [FromBody] ProcurementLineItemSaveDto payload)
        {
            var response = await _procurementService.UpdateProcurementLineItemAsync(id, lineItemId, payload);
            return Ok(response);
        }

        [HttpPatch]
        [Route("procurements/{id}/lineItems/{lineItemId}")]
        public async Task<IActionResult> PatchProcurementLineItemAsync(
            Guid id,
            Guid lineItemId,
            [FromBody] ProcurementLineItemPatchDto payload)
        {
            var response = await _procurementService.PatchProcurementLineItemAsync(id, lineItemId, payload);
            return Ok(response);
        }

        [HttpDelete]
        [Route("procurements/{id}/lineItems/{lineItemId}")]
        public async Task<IActionResult> DeleteProcurementLineItemAsync(
            Guid id,
            Guid lineItemId)
        {
            var response = await _procurementService.DeleteProcurementLineItemAsync(id, lineItemId);
            return Ok(response);
        }

        [HttpPost]
        [Route("procurements/export")]
        [ProducesResponseType(typeof(Response<JobSummaryDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> ExportAsync([FromBody] ReportExportRequestDto payload)
            => Ok(await _procurementService.ExportAsync(payload));
    }
}

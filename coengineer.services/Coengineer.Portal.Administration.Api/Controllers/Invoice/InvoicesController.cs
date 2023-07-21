using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    public class InvoicesController : ControllerBase
    { 
        private readonly IInvoiceService _invoiceService;

        public InvoicesController(IInvoiceService invoiceService)
        { 
            _invoiceService = invoiceService;
        }

        [HttpGet]
        [Route("invoices")]
        public async Task<IActionResult> GetAllAsync([FromQuery] InvoicesCriteriaDto criteria)
        {
            var entities = await _invoiceService.GetInvoicesAsync(criteria);
            return Ok(entities);
        }

        [HttpGet]
        [Route("invoices/{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var entity = await _invoiceService.GetInvoiceAsync(id);
            return Ok(entity);
        }

        [HttpPost]
        [Route("invoices")]
        public async Task<IActionResult> CreateAsync([FromBody] InvoiceCreateDto createPayload)
        {
            var entity = await _invoiceService.CreateInvoiceAsync(createPayload);
            return Ok(entity);
        }

        [HttpPut]
        [Route("invoices/{id}")]
        public async Task<IActionResult> UpdateAsync(
            Guid id,
            [FromBody] InvoiceUpdateDto updatePayload)
        {
            var entity = await _invoiceService.UpdateInvoiceAsync(id, updatePayload);
            return Ok(entity);
        }

        [HttpPatch]
        [Route("invoices/{id}")]
        public async Task<IActionResult> PatchAsync(
            Guid id,
            [FromBody] InvoicePatchDto payload)
        {
            var response = await _invoiceService.PatchInvoiceAsync(id, payload);
            return Ok(response);
        }

        [HttpDelete]
        [Route("invoices/{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var response = await _invoiceService.DeleteInvoiceAsync(id);
            return Ok(response);
        }

        [HttpGet]
        [Route("invoices/{id}/lineItems")]
        public async Task<IActionResult> GetLineItemsAsync(Guid id)
        {
            var response = await _invoiceService.GetInvoiceLineItemsAsync(id);
            return Ok(response);
        }

        [HttpGet]
        [Route("invoices/{id}/lineItems/{lineItemId}")]
        public async Task<IActionResult> GetLineItemAsync(
            Guid id,
            Guid lineItemId)
        {
            var response = await _invoiceService.GetInvoiceLineItemAsync(id, lineItemId);
            return Ok(response);
        }

        [HttpPost]
        [Route("invoices/{id}/lineItems")]
        public async Task<IActionResult> CreateLineItemAsync(
            Guid id,
            [FromBody] InvoiceLineItemSaveDto payload)
        {
            var response = await _invoiceService.CreateInvoiceLineItemAsync(id, payload);
            return Ok(response);
        }

        [HttpPut]
        [Route("invoices/{id}/lineItems/{lineItemId}")]
        public async Task<IActionResult> UpdateLineItemAsync(
            Guid id,
            Guid lineItemId,
            [FromBody] InvoiceLineItemSaveDto payload)
        {
            var response = await _invoiceService.UpdateInvoiceLineItemAsync(id, lineItemId, payload);
            return Ok(response);
        }

        [HttpPatch]
        [Route("invoices/{id}/lineItems/{lineItemId}")]
        public async Task<IActionResult> PatchLineItemAsync(
            Guid id,
            Guid lineItemId,
            [FromBody] InvoiceLineItemPatchDto payload)
        {
            var response = await _invoiceService.PatchInvoiceLineItemAsync(id, lineItemId, payload);
            return Ok(response);
        }

        [HttpDelete]
        [Route("invoices/{id}/lineItems/{lineItemId}")]
        public async Task<IActionResult> DeleteLineItemAsync(
            Guid id,
            Guid lineItemId)
        {
            var response = await _invoiceService.DeleteInvoiceLineItemAsync(lineItemId);
            return Ok(response);
        }

        [HttpPost]
        [Route("invoices/export")]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> ExportAsync([FromBody] ReportExportRequestDto payload)
            => Ok(await _invoiceService.ExportAsync(payload));
    }
}

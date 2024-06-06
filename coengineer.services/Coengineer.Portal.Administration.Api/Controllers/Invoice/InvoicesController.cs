using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    /// <summary>
    /// Invoice controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class InvoicesController : ControllerBase
    { 
        private readonly IInvoiceService _invoiceService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="invoiceService">Invoices Service</param>
        public InvoicesController(IInvoiceService invoiceService)
        { 
            _invoiceService = invoiceService;
        }

        /// <summary>
        /// Get the list of invoices
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("invoices")]
        [ProducesResponseType(typeof(Response<List<InvoiceDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.InvoiceView, PermissionCode.ProjectView)]
        public async Task<IActionResult> GetAllAsync([FromQuery] InvoicesCriteriaDto criteria)
            => Ok(await _invoiceService.GetInvoicesAsync(criteria));

        /// <summary>
        /// Gets the invoice details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("invoices/{id}")]
        [ProducesResponseType(typeof(Response<InvoiceDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.InvoiceView, PermissionCode.ProjectView)]
        public async Task<IActionResult> GetAsync(Guid id)
            => Ok(await _invoiceService.GetInvoiceAsync(id));

        /// <summary>
        /// Creates the Invoice
        /// </summary>
        /// <param name="payload">Payload to create the entity.</param>
        [HttpPost]
        [Route("invoices")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.InvoiceEdit)]
        public async Task<IActionResult> CreateAsync([FromBody] InvoiceCreateDto createPayload)
            => Ok(await _invoiceService.CreateInvoiceAsync(createPayload));

        /// <summary>
        /// Updates the Invoice by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        /// <param name="updatePayload">Payload to update the entity.</param>
        [HttpPut]
        [Route("invoices/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.InvoiceEdit)]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] InvoiceUpdateDto updatePayload)
            => Ok(await _invoiceService.UpdateInvoiceAsync(id, updatePayload));

        /// <summary>
        /// Patches the Invoice by id
        /// </summary>
        /// <param name="id">Id of the target entity to be patched.</param>
        /// <param name="payload">Payload to patched the entity.</param>
        [HttpPatch]
        [Route("invoices/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.InvoiceEdit)]
        public async Task<IActionResult> PatchAsync(Guid id, [FromBody] InvoicePatchDto payload)
            => Ok(await _invoiceService.PatchInvoiceAsync(id, payload));

        /// <summary>
        /// Deletes the Invoice by Id (Soft Delete)
        /// </summary>
        /// <param name="id">Id of the Invoice</param>
        [HttpDelete]
        [Route("invoices/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.InvoiceEdit)]
        public async Task<IActionResult> DeleteAsync(Guid id)
            => Ok(await _invoiceService.DeleteInvoiceAsync(id));

        /// <summary>
        /// Raise the invoice and submit for approval
        /// </summary>
        /// <param name="id">The id of the entity invoice.</param>
        [HttpPost]
        [Route("invoices/{id}/raise")]
        [AuthorizePermission(PermissionCode.InvoiceEdit)]
        [ProducesResponseType(typeof(Response<InvoiceDetailSummaryDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RaiseInvoiceAsync(Guid id)
            => Ok(await _invoiceService.RaiseInvoiceAsync(id));

        /// <summary>
        /// Gets the Invoice Line Items List
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("invoices/{id}/lineItems")]
        [ProducesResponseType(typeof(Response<List<InvoiceLineItemDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.InvoiceView, PermissionCode.ProjectView)]
        public async Task<IActionResult> GetLineItemsAsync(Guid id)
            => Ok(await _invoiceService.GetInvoiceLineItemsAsync(id));

        /// <summary>
        /// Gets specific Invoice Line Item
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        /// <param name="lineItemId">Id of the specific line item to obtain.</param>
        [HttpGet]
        [Route("invoices/{id}/lineItems/{lineItemId}")]
        [ProducesResponseType(typeof(Response<InvoiceLineItemDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<InvoiceLineItemDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.InvoiceView, PermissionCode.ProjectView)]
        public async Task<IActionResult> GetLineItemAsync(Guid id, Guid lineItemId)
            => Ok(await _invoiceService.GetInvoiceLineItemAsync(id, lineItemId));

        /// <summary>
        /// Creates a Invoice Line Item
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("invoices/{id}/lineItems")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.InvoiceEdit)]
        public async Task<IActionResult> CreateLineItemAsync(Guid id, [FromBody] InvoiceLineItemSaveDto payload)
            => Ok(await _invoiceService.CreateInvoiceLineItemAsync(id, payload));

        /// <summary>
        /// Updates a Invoice Line Item
        /// </summary>
        /// <param name="id">Id of the parent entity of the item.</param>
        /// <param name="lineItemId">Id of the entity line item to update.</param>
        /// <param name="payload">Entity payload to update.</param>
        [HttpPut]
        [Route("invoices/{id}/lineItems/{lineItemId}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.InvoiceEdit)]
        public async Task<IActionResult> UpdateLineItemAsync(Guid id, Guid lineItemId, [FromBody] InvoiceLineItemSaveDto payload)
            => Ok(await _invoiceService.UpdateInvoiceLineItemAsync(id, lineItemId, payload));

        /// <summary>
        /// Patches a Invoice Line Item
        /// </summary>
        /// <param name="id">The id of the invoice.</param>
        /// <param name="lineItemId">The line item id of the invoice.</param>
        /// <param name="payload">The updated payload to be patched.</param>
        [HttpPatch]
        [Route("invoices/{id}/lineItems/{lineItemId}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.InvoiceEdit)]
        public async Task<IActionResult> PatchLineItemAsync(Guid id, Guid lineItemId, [FromBody] InvoiceLineItemPatchDto payload)
            => Ok(await _invoiceService.PatchInvoiceLineItemAsync(id, lineItemId, payload));

        /// <summary>
        /// Deletes a Invoice Line Item
        /// </summary>
        /// <param name="id">Id of the Invoice</param>
        /// <param name="lineItemId">Line Item Id of the Invoice Line Item</param>
        [HttpDelete]
        [Route("invoices/{id}/lineItems/{lineItemId}")]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.InvoiceEdit)]
        public async Task<IActionResult> DeleteLineItemAsync(Guid id, Guid lineItemId)
            => Ok(await _invoiceService.DeleteInvoiceLineItemAsync(lineItemId));

        /// <summary>
        /// Gets the attachments of the invoice returned as zip file
        /// </summary>
        /// <param name="id">The id of the entity procurement.</param>
        [HttpGet]
        [Route("invoices/{id}/attachments")]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ProcurementView)]
        public async Task<IActionResult> GetInvoiceAttachmentsByZipAsync(Guid id)
            => Ok(await _invoiceService.GetInvoiceAttachmentsByZipAsync(id));

        /// <summary>
        /// Gets the summary of the invoice
        /// </summary>
        /// <param name="id">The id of the entity invoice.</param>
        [HttpGet]
        [Route("invoices/{id}/summary")]
        [AuthorizePermission(PermissionCode.InvoiceView)]
        [ProducesResponseType(typeof(Response<InvoiceDetailSummaryDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetInvoiceDetailSummaryAsync(Guid id)
            => Ok(await _invoiceService.GetInvoiceDetailSummaryAsync(id));

        /// <summary>
        /// Splits the invoice and its items
        /// </summary>
        /// <param name="id">The id of the entity invoice.</param>
        /// <param name="payload">Payload to create the entity.</param>
        [HttpPost]
        [Route("invoices/{id}/split")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.InvoiceEdit)]
        public async Task<IActionResult> SplitInvoiceAsync(Guid id, [FromBody] InvoiceSplitSaveDto payload)
            => Ok(await _invoiceService.SplitInvoiceAsync(id, payload));
    }
}

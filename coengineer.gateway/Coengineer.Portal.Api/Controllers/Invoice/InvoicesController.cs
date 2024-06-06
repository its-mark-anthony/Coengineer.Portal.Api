using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Invoice controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class InvoicesController : ApiControllerBase
    {
        private readonly IApiInvoiceService _apiInvoiceService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiInvoiceService">API Invoices Service</param>
        public InvoicesController(
            IMapper mapper,
            ILogger<InvoicesController> logger,
            IApiInvoiceService apiInvoiceService)
                : base(logger, mapper)
        {
            _apiInvoiceService = apiInvoiceService;
        }

        /// <summary>
        /// Get the list of invoices
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("invoices")]
        [ProducesResponseType(typeof(Response<List<InvoiceDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(
            PermissionCode.InvoiceView,
            PermissionCode.ProjectView
        )]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] InvoicesCriteriaDto criteria)
        {
            var response = await _apiInvoiceService.GetInvoicesAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the invoice details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("invoices/{id}")]
        [ProducesResponseType(typeof(Response<InvoiceDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(
            PermissionCode.InvoiceView,
            PermissionCode.ProjectView
        )]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var response = await _apiInvoiceService.GetInvoiceAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the Invoice
        /// </summary>
        /// <param name="payload">Payload to create the entity.</param>
        [HttpPost]
        [Route("invoices")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.InvoiceEdit)]
        public async Task<IActionResult> CreateAsync([FromBody] InvoiceCreateDto payload)
        {
            var response = await _apiInvoiceService.CreateInvoiceAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the Invoice by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPut]
        [Route("invoices/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.InvoiceEdit)]
        public async Task<IActionResult> UpdateAsync(Guid id,
            [FromBody] InvoiceUpdateDto payload)
        {
            var response = await _apiInvoiceService.UpdateInvoiceAsync(id, payload);
            return ApiResponse(response);
        }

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
        public async Task<IActionResult> PatchAsync(
            Guid id,
            [FromBody] InvoicePatchDto payload)
        {
            var response = await _apiInvoiceService.PatchInvoiceAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Raise the invoice and submit for approval
        /// </summary>
        /// <param name="id">The id of the entity invoice.</param>
        [HttpPost]
        [Route("invoices/{id}/raise")]
        [AuthorizePermission(PermissionCode.InvoiceEdit)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RaiseInvoiceAsync(Guid id)
            => Ok(await _apiInvoiceService.RaiseInvoiceAsync(id));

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
        {
            var response = await _apiInvoiceService.DeleteInvoiceAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the Invoice Line Items List
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("invoices/{id}/lineItems")]
        [ProducesResponseType(typeof(Response<List<InvoiceLineItemDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(
            PermissionCode.InvoiceView,
            PermissionCode.ProjectView
        )]
        public async Task<IActionResult> GetLineItemsAsync(Guid id)
        {
            var response = await _apiInvoiceService.GetInvoiceLineItemsAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets specific Invoice Line Item
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        /// <param name="lineItemId">Id of the specific line item to obtain.</param>
        [HttpGet]
        [Route("invoices/{id}/lineItems/{lineItemId}")]
        [ProducesResponseType(typeof(Response<InvoiceLineItemDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<InvoiceLineItemDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(
            PermissionCode.InvoiceView,
            PermissionCode.ProjectView
        )]
        public async Task<IActionResult> GetLineItemAsync(
            Guid id,
            Guid lineItemId)
        {
            var response = await _apiInvoiceService.GetInvoiceLineItemAsync(id, lineItemId);
            return ApiResponse(response);
        }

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
        public async Task<IActionResult> CreateLineItemAsync(
            Guid id,
            [FromBody] InvoiceLineItemSaveDto payload)
        {
            var response = await _apiInvoiceService.CreateInvoiceLineItemAsync(id, payload);
            return ApiResponse(response);
        }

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
        public async Task<IActionResult> UpdateLineItemAsync(
            Guid id,
            Guid lineItemId,
            [FromBody] InvoiceLineItemSaveDto payload)
        {
            var response = await _apiInvoiceService.UpdateInvoiceLineItemAsync(id, lineItemId, payload);
            return ApiResponse(response);
        }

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
        public async Task<IActionResult> PatchLineItemAsync(
            Guid id,
            Guid lineItemId,
            [FromBody] InvoiceLineItemPatchDto payload)
        {
            var response = await _apiInvoiceService.PatchInvoiceLineItemAsync(id, lineItemId, payload);
            return ApiResponse(response);
        }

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
        public async Task<IActionResult> DeleteLineItemAsync(
            Guid id,
            Guid lineItemId)
        {
            var response = await _apiInvoiceService.DeleteInvoiceLineItemAsync(id, lineItemId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Generate and export invoice
        /// </summary>
        /// <param name="payload">Export payload for filtering and exporting information</param>
        [HttpPost]
        [Route("invoices/export")]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.InvoiceView)]
        public async Task<IActionResult> ExportAsync([FromBody] ReportExportRequestDto payload)
        {
            var response = await _apiInvoiceService.ExportAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the generate invoice and preview it
        /// </summary>
        /// <param name="id">The id of the entity invoice.</param>
        [HttpGet]
        [Route("invoices/{id}/preview")]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.InvoiceView)]
        public async Task<IActionResult> GetInvoicePreviewAsync(Guid id)
            => ApiResponse(await _apiInvoiceService.GetInvoicePreviewAsync(id));

        /// <summary>
        /// Gets the attachments of the invoice returned as zip file
        /// </summary>
        /// <param name="id">The id of the entity invoice.</param>
        [HttpGet]
        [Route("invoices/{id}/attachments")]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.InvoiceView)]
        public async Task<IActionResult> GetInvoiceAttachmentsByZipAsync(Guid id)
            => ApiResponse(await _apiInvoiceService.GetInvoiceAttachmentsByZipAsync(id));

        /// <summary>
        /// Gets the summary of the invoice
        /// </summary>
        /// <param name="id">The id of the entity invoice.</param>
        [HttpGet]
        [Route("invoices/{id}/summary")]
        [AuthorizePermission(PermissionCode.InvoiceView)]
        [ProducesResponseType(typeof(Response<InvoiceDetailSummaryDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetInvoiceDetailSummaryAsync(Guid id)
            => ApiResponse(await _apiInvoiceService.GetInvoiceDetailSummaryAsync(id));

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
            => ApiResponse(await _apiInvoiceService.SplitInvoiceAsync(id, payload));

    }
}

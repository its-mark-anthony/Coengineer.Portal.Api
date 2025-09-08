using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    /// <summary>
    /// Procurement controller class
    /// </summary>
    /// <param name="procurementService">Procurement Service</param>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class ProcurementsController(IProcurementService procurementService) : ControllerBase
    {
        private readonly IProcurementService procurementService = procurementService;

        /// <summary>
        /// Gets the list of Procurements
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("procurements")]
        [ProducesResponseType(typeof(Response<List<ProcurementDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(
            PermissionCode.ProcurementView,
            PermissionCode.ProjectView
        )]
        public async Task<IActionResult> GetProcurementsAsync([FromQuery] ProcurementsCriteriaDto criteria)
            => Ok(await procurementService.GetProcurementsAsync(criteria));

        /// <summary>
        /// Gets the list of Procurement summaries
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("procurements/summaries")]
        [ProducesResponseType(typeof(Response<List<ProcurementDetailSummaryDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(
            PermissionCode.ProcurementView,
            PermissionCode.ProjectView
        )]
        public async Task<IActionResult> GetProcurementSummariesAsync([FromQuery] ProcurementsCriteriaDto criteria)
            => Ok(await procurementService.GetProcurementSummariesAsync(criteria));

        /// <summary>
        /// Gets the Procurement information by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("procurements/{id}")]
        [ProducesResponseType(typeof(Response<ProcurementDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProcurementDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(
            PermissionCode.ProcurementView,
            PermissionCode.ProjectView
        )]
        public async Task<IActionResult> GetProcurementAsync(Guid id)
        {
            var response = await procurementService.GetProcurementAsync(id);
            return Ok(response);
        }

        /// <summary>
        /// Creates the Procurement
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("procurements")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProcurementManage)]
        public async Task<IActionResult> CreateProcurementAsync([FromBody] ProcurementCreateDto payload)
        {
            var response = await procurementService.CreateProcurementAsync(payload);
            return Ok(response);
        }

        /// <summary>
        /// Updates the Procurement by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPut]
        [Route("procurements/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProcurementManage)]
        public async Task<IActionResult> UpdateProcurementAsync(
            Guid id,
            [FromBody] ProcurementUpdateDto payload)
        {
            var response = await procurementService.UpdateProcurementAsync(id, payload);
            return Ok(response);
        }

        /// <summary>
        /// Patches the Procurement by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPatch]
        [Route("procurements/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProcurementManage)]
        public async Task<IActionResult> PatchProcurementAsync(
            Guid id,
            [FromBody] ProcurementPatchDto payload)
        {
            var response = await procurementService.PatchProcurementAsync(id, payload);
            return Ok(response);
        }

        /// <summary>
        /// Clones the selected Procurement
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        [HttpGet]
        [Route("procurements/{id}/clone")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProcurementManage)]
        public async Task<IActionResult> CloneProcurementAsync(
            Guid id)
        {
            var response = await procurementService.CloneProcurementAsync(id);
            return Ok(response);
        }

        /// <summary>
        /// Gets the Procurement Line Items List
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("procurements/{id}/lineItems")]
        [ProducesResponseType(typeof(Response<List<ProcurementLineItemDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(
            PermissionCode.ProcurementView,
            PermissionCode.ProjectView
        )]
        public async Task<IActionResult> GetProcurementLineItemsAsync(Guid id)
        {
            var response = await procurementService.GetProcurementLineItemsAsync(id);
            return Ok(response);
        }

        /// <summary>
        /// Gets specific Procurement Line Item
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        /// <param name="lineItemId">Id of the specific item to obtain.</param>
        [HttpGet]
        [Route("procurements/{id}/lineItems/{lineItemId}")]
        [ProducesResponseType(typeof(Response<ProcurementLineItemDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProcurementLineItemDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(
            PermissionCode.ProcurementView,
            PermissionCode.ProjectView
        )]
        public async Task<IActionResult> GetProcurementLineItemAsync(
            Guid id,
            Guid lineItemId)
        {
            var response = await procurementService.GetProcurementLineItemAsync(id, lineItemId);
            return Ok(response);
        }

        /// <summary>
        /// Creates a Procurement Line Item
        /// </summary>
        /// <param name="id">Id of the Procurement</param>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("procurements/{id}/lineItems")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProcurementManage)]
        public async Task<IActionResult> CreateProcurementLineItemAsync(
            Guid id,
            [FromBody] ProcurementLineItemSaveDto payload)
        {
            var response = await procurementService.CreateProcurementLineItemAsync(id, payload);
            return Ok(response);
        }

        /// <summary>
        /// Updates a Procurement Line Item
        /// </summary>
        /// <param name="id">Id of the Procurement</param>
        /// <param name="lineItemId">Line Item Id of the Procurement Line Item</param>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPut]
        [Route("procurements/{id}/lineItems/{lineItemId}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProcurementManage)]
        public async Task<IActionResult> UpdateProcurementLineItemAsync(
            Guid id,
            Guid lineItemId,
            [FromBody] ProcurementLineItemSaveDto payload)
        {
            var response = await procurementService.UpdateProcurementLineItemAsync(id, lineItemId, payload);
            return Ok(response);
        }

        /// <summary>
        /// Patches a Procurement Line Item
        /// </summary>
        /// <param name="id">The id of the procurement.</param>
        /// <param name="lineItemId">The line item id of the procurement.</param>
        /// <param name="payload">The updated payload to be patched.</param>
        [HttpPatch]
        [Route("procurements/{id}/lineItems/{lineItemId}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProcurementManage)]
        public async Task<IActionResult> PatchProcurementLineItemAsync(
            Guid id,
            Guid lineItemId,
            [FromBody] ProcurementLineItemPatchDto payload)
        {
            var response = await procurementService.PatchProcurementLineItemAsync(id, lineItemId, payload);
            return Ok(response);
        }

        /// <summary>
        /// Deletes a Procurement Line Item
        /// </summary>
        /// <param name="id">Id of the Procurement</param>
        /// <param name="lineItemId">Line Item Id of the Procurement Line Item</param>
        [HttpDelete]
        [Route("procurements/{id}/lineItems/{lineItemId}")]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProcurementManage)]
        public async Task<IActionResult> DeleteProcurementLineItemAsync(
            Guid id,
            Guid lineItemId)
        {
            var response = await procurementService.DeleteProcurementLineItemAsync(id, lineItemId);
            return Ok(response);
        }

        /// <summary>
        /// Gets the attachments of the procurement returned as zip file
        /// </summary>
        /// <param name="id">The id of the entity procurement.</param>
        [HttpGet]
        [Route("procurements/{id}/attachments")]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ProcurementView)]
        public async Task<IActionResult> GetProcurementAttachmentsByZipAsync(Guid id)
            => Ok(await procurementService.GetProcurementAttachmentsByZipAsync(id));

        /// <summary>
        /// Gets the summary of the procurements
        /// </summary>
        /// <param name="id">The id of the entity procurement.</param>
        [HttpGet]
        [Route("procurements/{id}/summary")]
        [AuthorizePermission(PermissionCode.ProcurementView)]
        [ProducesResponseType(typeof(Response<ProcurementDetailSummaryDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetProcurementDetailSummaryAsync(Guid id)
            => Ok(await procurementService.GetProcurementDetailSummaryAsync(id));

        #region Vendor Invoices
        /// <summary>
        /// Get Procurement Vendor Invoices
        /// </summary>
        /// <param name="id">The id of the entity procurement.</param>
        /// <returns>Attachment zip file</returns>
        [HttpGet]
        [Route("procurements/{id}/vendor-invoices")]
        [ProducesResponseType(typeof(Response<List<ProcurementVendorInvoiceDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProcurementView)]
        public async Task<IActionResult> GetProcurementInvoiceVendorsByZipAsync(Guid id)
            => Ok(await procurementService.GetProcurementVendorInvoicesAsync(id));

        /// <summary>
        /// Upload Procurement Vendor Invoices
        /// </summary>
        /// <param name="id">The id of the entity procurement.</param>
        /// <param name="payload">Entity payload to upload vendor invoice.</param>
        [HttpPost]
        [Route("procurements/{id}/vendor-invoices")]
        [ProducesResponseType(typeof(Response<IdsResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdsResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProcurementManage)]
        public async Task<IActionResult> UploadProcurementVendorInvoiceAsync(Guid id, [FromBody] AttachmentRequestsDto payload)
            => Ok(await procurementService.UploadProcurementVendorInvoiceAsync(id, payload));

        /// <summary>
        /// Upload Procurement Vendor Invoices
        /// </summary>
        /// <param name="id">The id of the entity procurement.</param>
        /// <param name="invoiceId">The id of the entity vendor invoice.</param>
        [HttpDelete]
        [Route("procurements/{id}/vendor-invoices/{invoiceId}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProcurementManage)]
        public async Task<IActionResult> RemoveProcurementVendorInvoiceAsync(Guid id, Guid invoiceId)
            => Ok(await procurementService.RemoveProcurementVendorInvoiceAsync(id, invoiceId));

        /// <summary>
        /// Get Procurement Vendor Invoice file
        /// </summary>
        /// <param name="id">The id of the entity procurement.</param>
        /// <param name="invoiceId">The id of the entity procurement vendor invoice.</param>
        /// <returns>Attachment file</returns>
        [HttpGet]
        [Route("procurements/{id}/vendor-invoices/{invoiceId}/download")]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ProcurementView)]
        public async Task<IActionResult> GetProcurementVendorInvoiceFileAsync(Guid id, Guid invoiceId)
            => Ok(await procurementService.GetProcurementVendorInvoiceFileAsync(id, invoiceId));

        /// <summary>
        /// Get Procurement Vendor Invoices file by Zip
        /// </summary>
        /// <param name="id">The id of the entity procurement.</param>
        /// <returns>Attachment Zip file</returns>
        [HttpGet]
        [Route("procurements/{id}/vendor-invoices/download")]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ProcurementView)]
        public async Task<IActionResult> GetProcurementVendorInvoicesByZipAsync(Guid id)
            => Ok(await procurementService.GetProcurementVendorInvoicesByZipAsync(id));
        #endregion

        #region Dockets
        /// <summary>
        /// Get Procurement Dockets
        /// </summary>
        /// <param name="id">The id of the entity procurement.</param>
        /// <returns>Procurement Docket listing</returns>
        [HttpGet]
        [Route("procurements/{id}/dockets")]
        [ProducesResponseType(typeof(Response<List<ProcurementDocketDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProcurementView)]
        public async Task<IActionResult> GetProcurementDocketsAsync(Guid id)
            => Ok(await procurementService.GetProcurementDocketsAsync(id));

        /// <summary>
        /// Upload Procurement Dockets
        /// </summary>
        /// <param name="id">The id of the entity procurement.</param>
        /// <param name="payload">Entity payload to upload dockets.</param>
        [HttpPost]
        [Route("procurements/{id}/dockets")]
        [ProducesResponseType(typeof(Response<IdsResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdsResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProcurementManage)]
        public async Task<IActionResult> UploadProcurementDocketAsync(Guid id, [FromBody] AttachmentRequestsDto payload)
            => Ok(await procurementService.UploadProcurementDocketAsync(id, payload));

        /// <summary>
        /// Remove Procurement Docket
        /// </summary>
        /// <param name="id">The id of the entity procurement.</param>
        /// <param name="docketId">The id of the entity docket.</param>
        [HttpDelete]
        [Route("procurements/{id}/dockets/{docketId}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProcurementManage)]
        public async Task<IActionResult> RemoveProcurementDocketAsync(Guid id, Guid docketId)
            => Ok(await procurementService.RemoveProcurementDocketAsync(id, docketId));

        /// <summary>
        /// Get Procurement Docket file
        /// </summary>
        /// <param name="id">The id of the entity procurement.</param>
        /// <param name="docketId">The id of the entity procurement docket.</param>
        /// <returns>Attachment file</returns>
        [HttpGet]
        [Route("procurements/{id}/dockets/{docketId}/download")]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ProcurementView)]
        public async Task<IActionResult> GetProcurementDocketFileAsync(Guid id, Guid docketId)
            => Ok(await procurementService.GetProcurementDocketFileAsync(id, docketId));

        /// <summary>
        /// Get Procurement Dockets file by Zip
        /// </summary>
        /// <param name="id">The id of the entity procurement.</param>
        /// <returns>Attachment Zip file</returns>
        [HttpGet]
        [Route("procurements/{id}/dockets/download")]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ProcurementView)]
        public async Task<IActionResult> GetProcurementDocketsByZipAsync(Guid id)
            => Ok(await procurementService.GetProcurementDocketsByZipAsync(id));
        #endregion

        #region Invoices
        /// <summary>
        /// Get Procurement Invoices
        /// </summary>
        /// <param name="id">The id of the entity procurement.</param>
        /// <returns>Procurement Invoice listing</returns>
        [HttpGet]
        [Route("procurements/{id}/invoices")]
        [ProducesResponseType(typeof(Response<List<ProcurementInvoiceDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProcurementView)]
        public async Task<IActionResult> GetProcurementInvoicesAsync(Guid id)
            => Ok(await procurementService.GetProcurementInvoicesAsync(id));

        /// <summary>
        /// Upload Procurement Dockets
        /// </summary>
        /// <param name="id">The id of the entity procurement.</param>
        /// <param name="payload">Entity payload to upload dockets.</param>
        [HttpPost]
        [Route("procurements/{id}/invoices")]
        [ProducesResponseType(typeof(Response<IdsResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdsResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProcurementManage)]
        public async Task<IActionResult> UploadProcurementInvoiceAsync(Guid id, [FromBody] AttachmentRequestsDto payload)
            => Ok(await procurementService.UploadProcurementInvoiceAsync(id, payload));

        /// <summary>
        /// Remove Procurement Invoice
        /// </summary>
        /// <param name="id">The id of the entity procurement.</param>
        /// <param name="invoiceId">The id of the entity procurement invoice.</param>
        [HttpDelete]
        [Route("procurements/{id}/invoices/{invoiceId}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProcurementManage)]
        public async Task<IActionResult> RemoveProcurementInvoiceAsync(Guid id, Guid invoiceId)
            => Ok(await procurementService.RemoveProcurementInvoiceAsync(id, invoiceId));

        /// <summary>
        /// Get Procurement Invoice file
        /// </summary>
        /// <param name="id">The id of the entity procurement.</param>
        /// <param name="invoiceId">The id of the entity procurement invoice.</param>
        /// <returns>Attachment file</returns>
        [HttpGet]
        [Route("procurements/{id}/invoices/{invoiceId}/download")]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ProcurementView)]
        public async Task<IActionResult> GetProcurementInvoiceFileAsync(Guid id, Guid invoiceId)
            => Ok(await procurementService.GetProcurementInvoiceFileAsync(id, invoiceId));

        /// <summary>
        /// Get Procurement Invoices file by Zip
        /// </summary>
        /// <param name="id">The id of the entity procurement.</param>
        /// <returns>Attachment Zip file</returns>
        [HttpGet]
        [Route("procurements/{id}/invoices/download")]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ProcurementView)]
        public async Task<IActionResult> GetProcurementInvoicesByZipAsync(Guid id)
            => Ok(await procurementService.GetProcurementInvoicesByZipAsync(id));
        #endregion
    }
}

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
    /// Vendor controller class
    /// </summary>
    /// <param name="vendorService">Vendors Service</param>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class VendorsController(IVendorService vendorService) : ControllerBase
    { 
        private readonly IVendorService _vendorService = vendorService;

        #region Vendor CRUD Operations
        /// <summary>
        /// Get the list of vendors
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("vendors")]
        [AuthorizePermission(PermissionCode.VendorView)]
        [ProducesResponseType(typeof(Response<List<VendorDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetVendorsAsync([FromQuery] VendorCriteriaDto criteria)
            => Ok(await _vendorService.GetVendorsAsync(criteria));

        /// <summary>
        /// Gets the vendor details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("vendors/{id}")]
        [AuthorizePermission(PermissionCode.VendorView)]
        [ProducesResponseType(typeof(Response<VendorDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetVendorAsync(Guid id)
            => Ok(await _vendorService.GetVendorAsync(id));

        /// <summary>
        /// Create vendor
        /// </summary>
        /// <param name="payload">Payload to create the entity.</param>
        [HttpPost]
        [Route("vendors")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.VendorEdit)]
        public async Task<IActionResult> CreateAsync([FromBody] VendorCreateDto payload)
            => Ok(await _vendorService.CreateVendorAsync(payload));

        /// <summary>
        /// Patches the Vendor by id
        /// </summary>
        /// <param name="id">Id of the target entity to be patched.</param>
        /// <param name="payload">Payload to patched the entity.</param>
        [HttpPut]
        [Route("vendors/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.VendorEdit)]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] VendorUpdateDto payload)
            => Ok(await _vendorService.UpdateVendorAsync(id, payload));

        /// <summary>
        /// Patches the Vendor by id
        /// </summary>
        /// <param name="id">Id of the target entity to be patched.</param>
        /// <param name="payload">Payload to patched the entity.</param>
        [HttpPatch]
        [Route("vendors/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.VendorEdit)]
        public async Task<IActionResult> PatchAsync(Guid id, [FromBody] VendorPatchDto payload)
            => Ok(await _vendorService.PatchVendorAsync(id, payload));

        /// <summary>
        /// Deletes the Vendor by id
        /// </summary>
        /// <param name="id">Id of the target entity to be deleted.</param>
        [HttpDelete]
        [Route("vendors/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.VendorEdit)]
        public async Task<IActionResult> DeleteAsync(Guid id)
            => Ok(await _vendorService.DeleteVendorAsync(id));
        #endregion

        #region Vendor Contact
        /// <summary>
        /// Gets the Vendor Contacts
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        /// <param name="filter">The filter criteria.</param>
        [HttpGet]
        [Route("vendors/{id}/contacts")]
        [ProducesResponseType(typeof(Response<List<ProcurementLineItemDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.VendorView)]
        public async Task<IActionResult> GetProcurementLineItemsAsync(Guid id, VendorContactCriteriaDto filter)
            => Ok(await _vendorService.GetVendorContactsAsync(id, filter));

        /// <summary>
        /// Gets the vendor contact by id
        /// </summary>
        /// <param name="id">Id of the vendor.</param>
        /// <param name="contactId">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("vendors/{id}/contacts/{contactId}")]
        [ProducesResponseType(typeof(Response<ProcurementLineItemDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProcurementLineItemDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.VendorView)]
        public async Task<IActionResult> GetVendorContactAsync(Guid id, Guid contactId)
            => Ok(await _vendorService.GetVendorContactAsync(id, contactId));

        /// <summary>
        /// Creates a vendor contact
        /// </summary>
        /// <param name="id">Id of the Procurement</param>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("vendors/{id}/contacts")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.VendorEdit)]
        public async Task<IActionResult> CreateVendorContactAsync(Guid id, [FromBody] VendorContactCreateDto payload)
            => Ok(await _vendorService.CreateVendorContactAsync(id, payload));

        /// <summary>
        /// Updates a vendor contact
        /// </summary>
        /// <param name="id">Id of the vendor.</param>
        /// <param name="contactId">Id of the entity to be updated.</param>
        /// <param name="payload">payload to update the entity.</param>
        [HttpPut]
        [Route("vendors/{id}/contacts/{contactId}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.VendorEdit)]
        public async Task<IActionResult> UpdateVendorContactAsync(Guid id, Guid contactId, [FromBody] VendorContactUpdateDto payload)
            => Ok(await _vendorService.UpdateVendorContactAsync(id, contactId, payload));

        /// <summary>
        /// Patches a vendor contact.
        /// </summary>
        /// <param name="id">The id of the vendor.</param>
        /// <param name="contactId">Id of the entity to be patched.</param>
        /// <param name="payload">payload to patch the entity.</param>
        [HttpPatch]
        [Route("vendors/{id}/contacts/{contactId}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.VendorEdit)]
        public async Task<IActionResult> PatchVendorContactAsync(Guid id, Guid contactId, [FromBody] VendorContactPatchDto payload)
            => Ok(await _vendorService.PatchVendorContactAsync(id, contactId, payload));

        /// <summary>
        /// Deletes a vendor contact
        /// </summary>
        /// <param name="id">Id of the vendor.</param>
        /// <param name="contactId">Id of the entity to be deleted.</param>
        [HttpDelete]
        [Route("vendors/{id}/contacts/{contactId}")]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.VendorEdit)]
        public async Task<IActionResult> DeleteVendorContactAsync(Guid id, Guid contactId)
            => Ok(await _vendorService.DeleteVendorContactAsync(id, contactId));
        #endregion

        #region Vendor Attachment
        /// <summary>
        /// Get Vendor Attachments
        /// </summary>
        /// <param name="id">The id of the entity procurement.</param>
        /// <returns>Vendor Attachment listing</returns>
        [HttpGet]
        [Route("vendors/{id}/attachments")]
        [ProducesResponseType(typeof(Response<List<AttachmentDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.VendorView)]
        public async Task<IActionResult> GetVendorAttachmentsAsync(Guid id)
            => Ok(await _vendorService.GetVendorAttachmentsAsync(id));

        /// <summary>
        /// Upload vendor attachments
        /// </summary>
        /// <param name="id">The id of the entity vendor.</param>
        /// <param name="payload">Entity payload to upload attachments.</param>
        [HttpPost]
        [Route("vendors/{id}/attachments")]
        [ProducesResponseType(typeof(Response<IdsResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdsResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.VendorEdit)]
        public async Task<IActionResult> UploadVendorAttachmentsAsync(Guid id, [FromBody] AttachmentRequestsDto payload)
            => Ok(await _vendorService.UploadVendorAttachmentsAsync(id, payload));

        /// <summary>
        /// Remove Procurement Docket
        /// </summary>
        /// <param name="id">The id of the entity procurement.</param>
        /// <param name="attachmentId">The id of the entity to be deleted.</param>
        [HttpDelete]
        [Route("vendors/{id}/attachments/{attachmentId}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.VendorEdit)]
        public async Task<IActionResult> RemoveVendorAttachmentAsync(Guid id, Guid attachmentId)
            => Ok(await _vendorService.RemoveVendorAttachmentAsync(id, attachmentId));

        /// <summary>
        /// Get vendor attachment file
        /// </summary>
        /// <param name="id">The id of the entity vendor.</param>
        /// <param name="attachmentId">The id of the entity to be obtained.</param>
        /// <returns>Attachment file</returns>
        [HttpGet]
        [Route("vendors/{id}/attachments/{attachmentId}/download")]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.VendorView)]
        public async Task<IActionResult> DownloadVendorAttachmentFileAsync(Guid id, Guid attachmentId)
            => Ok(await _vendorService.DownloadVendorAttachmentFileAsync(id, attachmentId));

        /// <summary>
        /// Get vendor attachment files by Zip
        /// </summary>
        /// <param name="id">The id of the entity vendor.</param>
        /// <returns>Attachment Zip file</returns>
        [HttpGet]
        [Route("vendors/{id}/attachments/download")]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.VendorView)]
        public async Task<IActionResult> DownloadVendorAttachmentByZipAsync(Guid id)
            => Ok(await _vendorService.DownloadVendorAttachmentByZipAsync(id));
        #endregion
    }
}

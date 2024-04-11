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
    /// Vendor controller class
    /// </summary>
    /// <remarks>
    /// Constructor
    /// </remarks>
    /// <param name="mapper">Data mapper</param>
    /// <param name="logger">Data logger</param>
    /// <param name="apiVendorService">API Vendors Service</param>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class VendorsController(
        IMapper mapper,
        ILogger<VendorsController> logger,
        IApiVendorService apiVendorService) : ApiControllerBase(logger, mapper)
    {
        private readonly IApiVendorService _apiVendorService = apiVendorService;

        /// <summary>
        /// Get the list of vendors
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("vendors")]
        [AuthorizePermission(PermissionCode.VendorView)]
        [ProducesResponseType(typeof(Response<List<VendorDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetVendorsAsync([FromQuery] VendorCriteriaDto criteria)
            => ApiResponse(await _apiVendorService.GetVendorsAsync(criteria));

        /// <summary>
        /// Gets the vendor details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("vendors/{id}")]
        [AuthorizePermission(PermissionCode.VendorView)]
        [ProducesResponseType(typeof(Response<VendorDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetVendorAsync(Guid id)
            => ApiResponse(await _apiVendorService.GetVendorAsync(id));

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
            => ApiResponse(await _apiVendorService.CreateVendorAsync(payload));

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
            => ApiResponse(await _apiVendorService.UpdateVendorAsync(id, payload));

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
            => ApiResponse(await _apiVendorService.PatchVendorAsync(id, payload));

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
            => ApiResponse(await _apiVendorService.DeleteVendorAsync(id));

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
            => ApiResponse(await _apiVendorService.GetVendorContactsAsync(id, filter));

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
            => ApiResponse(await _apiVendorService.GetVendorContactAsync(id, contactId));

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
            => ApiResponse(await _apiVendorService.CreateVendorContactAsync(id, payload));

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
            => ApiResponse(await _apiVendorService.UpdateVendorContactAsync(id, contactId, payload));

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
            => ApiResponse(await _apiVendorService.PatchVendorContactAsync(id, contactId, payload));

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
            => ApiResponse(await _apiVendorService.DeleteVendorContactAsync(id, contactId));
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
            => ApiResponse(await _apiVendorService.GetVendorAttachmentsAsync(id));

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
            => ApiResponse(await _apiVendorService.UploadVendorAttachmentsAsync(id, payload));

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
            => ApiResponse(await _apiVendorService.RemoveVendorAttachmentAsync(id, attachmentId));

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
            => ApiResponse(await _apiVendorService.DownloadVendorAttachmentFileAsync(id, attachmentId));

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
            => ApiResponse(await _apiVendorService.DownloadVendorAttachmentByZipAsync(id));
        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IVendorService : IEntityServiceBase
    {
        #region Vendor CRUD Operations
        /// <summary>
        /// Get the list of vendors
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        Task<Response<List<VendorDto>>> GetVendorsAsync(VendorCriteriaDto criteria);

        /// <summary>
        /// Gets the vendor details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        Task<Response<VendorDto>> GetVendorAsync(Guid id, bool downloadAttachment = true);

        /// <summary>
        /// Create vendor
        /// </summary>
        /// <param name="payload">Payload to create the entity.</param>
        Task<Response<IdResponseDto>> CreateVendorAsync(VendorCreateDto payload);

        /// <summary>
        /// Patches the Vendor by id
        /// </summary>
        /// <param name="id">Id of the target entity to be patched.</param>
        /// <param name="payload">Payload to patched the entity.</param>
        Task<Response<IdResponseDto>> UpdateVendorAsync(Guid id, VendorUpdateDto payload);

        /// <summary>
        /// Patches the Vendor by id
        /// </summary>
        /// <param name="id">Id of the target entity to be patched.</param>
        /// <param name="payload">Payload to patched the entity.</param>
        Task<Response<IdResponseDto>> PatchVendorAsync(Guid id, VendorPatchDto payload);

        /// <summary>
        /// Deletes the Vendor by id
        /// </summary>
        /// <param name="id">Id of the target entity to be deleted.</param>
        Task<Response<IdResponseDto>> DeleteVendorAsync(Guid id);
        #endregion

        #region Vendor Contact
        /// <summary>
        /// Gets the Vendor Contacts
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        /// <param name="filter">The filter criteria.</param>
        Task<Response<List<VendorContactDto>>> GetVendorContactsAsync(Guid id, VendorContactCriteriaDto criteria);

        /// <summary>
        /// Gets the vendor contact by id
        /// </summary>
        /// <param name="id">Id of the vendor.</param>
        /// <param name="contactId">Id of the entity to obtain.</param>
        Task<Response<VendorContactDto>> GetVendorContactAsync(Guid id, Guid contactId);

        /// <summary>
        /// Creates a vendor contact
        /// </summary>
        /// <param name="id">Id of the Procurement</param>
        /// <param name="payload">Entity payload to create.</param>
        Task<Response<IdResponseDto>> CreateVendorContactAsync(Guid id, VendorContactCreateDto payload);

        /// <summary>
        /// Updates a vendor contact
        /// </summary>
        /// <param name="id">Id of the vendor.</param>
        /// <param name="contactId">Id of the entity to be updated.</param>
        /// <param name="payload">payload to update the entity.</param>
        Task<Response<IdResponseDto>> UpdateVendorContactAsync(Guid id, Guid contactId, VendorContactUpdateDto payload);

        /// <summary>
        /// Patches a vendor contact.
        /// </summary>
        /// <param name="id">The id of the vendor.</param>
        /// <param name="contactId">Id of the entity to be patched.</param>
        /// <param name="payload">payload to patch the entity.</param>
        Task<Response<IdResponseDto>> PatchVendorContactAsync(
            Guid id,
            Guid contactId,
            VendorContactPatchDto payload);

        /// <summary>
        /// Deletes a vendor contact
        /// </summary>
        /// <param name="id">Id of the vendor.</param>
        /// <param name="contactId">Id of the entity to be deleted.</param>
        Task<Response<IdResponseDto>> DeleteVendorContactAsync(Guid id, Guid contactId);
        #endregion

        #region Vendor Attachment
        /// <summary>
        /// Get Vendor Attachments
        /// </summary>
        /// <param name="id">The id of the entity procurement.</param>
        /// <returns>Vendor Attachment listing</returns>
        Task<Response<List<AttachmentDto>>> GetVendorAttachmentsAsync(Guid id);

        /// <summary>
        /// Upload vendor attachments
        /// </summary>
        /// <param name="id">The id of the entity vendor.</param>
        /// <param name="payload">Entity payload to upload attachments.</param>
        Task<Response<IdResponseDto>> UploadVendorAttachmentsAsync(Guid id, AttachmentRequestsDto payload);

        /// <summary>
        /// Remove Procurement Docket
        /// </summary>
        /// <param name="id">The id of the entity procurement.</param>
        /// <param name="attachmentId">The id of the entity to be deleted.</param>
        Task<Response<IdResponseDto>> RemoveVendorAttachmentAsync(Guid id, Guid attachmentId);

        /// <summary>
        /// Get vendor attachment file
        /// </summary>
        /// <param name="id">The id of the entity vendor.</param>
        /// <param name="attachmentId">The id of the entity to be obtained.</param>
        /// <returns>Attachment file</returns>
        Task<Response<AttachmentDto>> DownloadVendorAttachmentFileAsync(Guid id, Guid attachmentId);

        /// <summary>
        /// Get vendor attachment files by Zip
        /// </summary>
        /// <param name="id">The id of the entity vendor.</param>
        /// <returns>Attachment Zip file</returns>
        Task<Response<AttachmentDto>> DownloadVendorAttachmentByZipAsync(Guid id);
        #endregion
    }
}

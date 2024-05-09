using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Storage;

using Hangfire;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public class VendorService(
        AdministrationDbContext context,
        IMapper mapper,
        ILogger<VendorService> logger,
        IAttachmentService attachmentService,

        IVendorQuery vendorQuery,
        IVendorCreateCommand createCommand,
        IVendorUpdateCommand updateCommand,
        IVendorDeleteCommand deleteCommand,

        IVendorContactQuery vendorContactQuery,
        IVendorContactCreateCommand createContactCommand,
        IVendorContactUpdateCommand updateContactCommand,
        IVendorContactDeleteCommand deleteContactCommand,

        IVendorAttachmentQuery vendorAttachmentQuery,
        IVendorAttachmentSaveCommand saveAttachmentCommand,
        IVendorAttachmentDeleteCommand deleteAttachmenteCommand)
        : EntityServiceBase<AdministrationDbContext>(context, context.UserContext, mapper, logger), IVendorService
    {
        private readonly IAttachmentService attachmentService = attachmentService;

        private readonly IVendorQuery vendorQuery = vendorQuery;
        private readonly IVendorCreateCommand createCommand = createCommand;
        private readonly IVendorUpdateCommand updateCommand = updateCommand;
        private readonly IVendorDeleteCommand deleteCommand = deleteCommand;

        private readonly IVendorContactQuery vendorContactQuery = vendorContactQuery;
        private readonly IVendorContactCreateCommand createContactCommand = createContactCommand;
        private readonly IVendorContactUpdateCommand updateContactCommand = updateContactCommand;
        private readonly IVendorContactDeleteCommand deleteContactCommand = deleteContactCommand;

        private readonly IVendorAttachmentQuery vendorAttachmentQuery = vendorAttachmentQuery;
        private readonly IVendorAttachmentSaveCommand saveAttachmentCommand = saveAttachmentCommand;
        private readonly IVendorAttachmentDeleteCommand deleteAttachmenteCommand = deleteAttachmenteCommand;

        public async Task<Response<List<VendorDto>>> GetVendorsAsync(VendorCriteriaDto criteria)
        {
            try
            {
                var listingCriteria = Mapper.Map<VendorQueryCriteria>(criteria);
                var vendors = await vendorQuery
                    .GetQuery(listingCriteria)
                    .ToListAsync();
                var totalCount = vendorQuery.GetTotalCount();

                return Response<List<VendorDto>>.Success(vendors, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error while retrieving vendors.");
                return Response<List<VendorDto>>.BadRequestError(
                    $"Error while retrieving vendors.");
            }
        }

        public async Task<Response<VendorDto>> GetVendorAsync(Guid id, bool downloadAttachment = true)
        {
            try
            {
                var vendor = await vendorQuery
                    .GetQuery(new VendorQueryCriteria() { Id = id, IncludeDetails = true })
                    .FirstOrDefaultAsync();
                if (vendor == null)
                    return Response<VendorDto>.NotFoundError($"Vendor with id {id} does not exist.");

                if (downloadAttachment)
                    await GetRelatedAttachmentsAsync(vendor);

                return Response<VendorDto>.Success(vendor);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error while retrieving vendor with id {id}.", id);
                return Response<VendorDto>.BadRequestError(
                    $"Error while retrieving vendor with id {id}.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateVendorAsync(VendorCreateDto payload)
        {
            try
            {
                var commandModel = Mapper.Map<VendorCreateCommandModel>(payload);
                await createCommand.ExecuteAsync(commandModel);

                var entityResult = createCommand.GetResult();

                await SaveRelatedAttachmentsAsync(entityResult, payload.Attachments);

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error while creating vendor.");
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating vendor.");
            }
        }

        public async Task<Response<IdResponseDto>> UpdateVendorAsync(Guid id, VendorUpdateDto payload)
        {
            try
            {
                var commandModel = Mapper.Map<VendorUpdateCommandModel>(payload);
                commandModel.VendorId = id;

                await updateCommand.ExecuteAsync(commandModel);

                var entityResult = updateCommand.GetResult();

                await SaveRelatedAttachmentsAsync(entityResult, payload.Attachments);

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error while updating vendor with id: {id}.", id);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating vendor.");
            }
        }

        public async Task<Response<IdResponseDto>> PatchVendorAsync(Guid id, VendorPatchDto patch)
        {
            try
            {
                var vendor = await vendorQuery
                    .GetQuery(new VendorQueryCriteria() { Id = id })
                    .FirstOrDefaultAsync();
                if (vendor == null)
                    return Response<IdResponseDto>.NotFoundError($"Vendor with id {id} does not exist.");

                return await ApplyPatchAsync<Vendor>(id, patch);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error while patching vendor with id: {id}.", id);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while patching vendor with id: {id}.");
            }
        }

        public async Task<Response<IdResponseDto>> DeleteVendorAsync(Guid id)
        {
            try
            {
                var vendor = await vendorQuery
                    .GetQuery(new VendorQueryCriteria() { Id = id })
                    .FirstOrDefaultAsync();
                if (vendor == null)
                    return Response<IdResponseDto>.NotFoundError($"Vendor with id {id} does not exist.");

                await deleteCommand.ExecuteAsync(new VendorDeleteCommandModel { VendorId = id });

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = id });
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error while deleting vendor with id: {id}.", id);
                return Response<IdResponseDto>.BadRequestError(
                     $"Error while deleting vendor with id: {id}.");
            }
        }

        #region Contacts
        public async Task<Response<List<VendorContactDto>>> GetVendorContactsAsync(Guid id, VendorContactCriteriaDto criteria)
        {
            try
            {
                var listingCriteria = Mapper.Map<VendorContactQueryFilter>(criteria);
                listingCriteria.VendorId = id;

                var vendorContact = await vendorContactQuery
                    .GetQuery(listingCriteria)
                    .ToListAsync();
                var totalCount = vendorContactQuery.GetTotalCount();

                return Response<List<VendorContactDto>>.Success(vendorContact, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error while retrieving vendor contacts.");
                return Response<List<VendorContactDto>>.BadRequestError(
                    $"Error while retrieving vendor contacts.");
            }
        }

        public async Task<Response<VendorContactDto>> GetVendorContactAsync(Guid id, Guid contactId)
        {
            try
            {
                var vendorContact = await vendorContactQuery
                    .GetQuery(new VendorContactQueryFilter
                    {
                        Id = contactId,
                        VendorId = id
                    })
                    .FirstOrDefaultAsync();
                if (vendorContact == null)
                {
                    Logger.LogError("Vendor Contact with Id: {contactId} is not found. Please try again.", contactId);
                    return Response<VendorContactDto>.NotFoundError(
                        $"Vendor Contact with id {contactId} is not found.");
                }

                return Response<VendorContactDto>.Success(vendorContact);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error while retrieving vendor contact with id: {contactId}.", contactId);
                return Response<VendorContactDto>.BadRequestError($"Error while retrieving vendor contact with id: {contactId}.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateVendorContactAsync(Guid id, VendorContactCreateDto payload)
        {
            try
            {
                var vendor = await vendorQuery
                    .GetQuery(new VendorQueryCriteria() { Id = id })
                    .FirstOrDefaultAsync();
                if (vendor == null)
                    return Response<IdResponseDto>.NotFoundError($"Vendor with id {id} does not exist.");

                var commandModel = Mapper.Map<VendorContactCreateCommandModel>(payload);
                commandModel.VendorId = id;
                await createContactCommand.ExecuteAsync(commandModel);

                var entityResult = createContactCommand.GetResult();

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error while creating vendor contact.");
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating vendor contact.");
            }
        }

        public async Task<Response<IdResponseDto>> UpdateVendorContactAsync(Guid id, Guid contactId, VendorContactUpdateDto payload)
        {
            try
            {
                var vendorContact = await vendorContactQuery
                    .GetQuery(new () { VendorId = id, Id = contactId })
                    .FirstOrDefaultAsync();
                if (vendorContact == null)
                    return Response<IdResponseDto>.NotFoundError($"Vendor contact with id {contactId} does not exist.");

                var commandModel = Mapper.Map<VendorContactUpdateCommandModel>(payload);
                commandModel.Id = contactId;

                await updateContactCommand.ExecuteAsync(commandModel);

                var entityResult = updateContactCommand.GetResult();

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error while updating vendor contact with id: {id}.", contactId);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating vendor contact.");
            }
        }

        public async Task<Response<IdResponseDto>> PatchVendorContactAsync(Guid id, Guid contactId, VendorContactPatchDto payload)
        {
            try
            {
                var vendorContact = await vendorContactQuery
                    .GetQuery(new() { VendorId = id, Id = contactId })
                    .FirstOrDefaultAsync();
                if (vendorContact == null)
                    return Response<IdResponseDto>.NotFoundError($"Vendor contact with id {contactId} does not exist.");

                return await ApplyPatchAsync<VendorContact>(contactId, payload);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error while patching vendor contact with id: {id}.", contactId);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while patching vendor contact with id: {contactId}.");
            }
        }

        public async Task<Response<IdResponseDto>> DeleteVendorContactAsync(Guid id, Guid contactId)
        {
            try
            {
                var vendorContact = await vendorContactQuery
                    .GetQuery(new() { VendorId = id, Id = contactId })
                    .FirstOrDefaultAsync();
                if (vendorContact == null)
                    return Response<IdResponseDto>.NotFoundError($"Vendor contact with id {contactId} does not exist.");

                await deleteContactCommand.ExecuteAsync(new () { VendorContactId = contactId });

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = id });
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error while deleting vendor contact with id: {id}.", id);
                return Response<IdResponseDto>.BadRequestError(
                     $"Error while deleting vendor contact with id: {id}.");
            }
        }
        #endregion

        #region Attachments
        public async Task<Response<List<AttachmentDto>>> GetVendorAttachmentsAsync(Guid id)
        {
            try
            {
                var vendor = await vendorQuery
                    .GetQuery(new VendorQueryCriteria() { Id = id })
                    .FirstOrDefaultAsync();
                if (vendor == null)
                    return Response<List<AttachmentDto>>.NotFoundError($"Vendor with id {id} does not exist.");

                var vendorAttachments = await vendorAttachmentQuery
                    .GetQuery(new VendorAttachmentFilter { VendorId = id })
                    .ToListAsync();
                var totalCount = vendorAttachmentQuery.GetTotalCount();

                return Response<List<AttachmentDto>>.Success(vendorAttachments, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error on obtaining vendor attachments, Vendor Id:{id}");
                return Response<List<AttachmentDto>>.BadRequestError(
                    $"Error on obtaining vendor attachments with id: {id}.");
            }
        }

        public async Task<Response<IdResponseDto>> UploadVendorAttachmentsAsync(Guid id, AttachmentRequestsDto payload)
        {
            try
            {
                var vendor = await vendorQuery
                    .GetQuery(new VendorQueryCriteria() { Id = id })
                    .FirstOrDefaultAsync();
                if (vendor == null)
                    return Response<IdResponseDto>.NotFoundError($"Vendor with id {id} does not exist.");

                await UploadRelatedAttachmentsAsync(vendor.Id, payload.Attachments);

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = id });
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while uploading vendor attachments.");
            }
        }

        public async Task<Response<IdResponseDto>> RemoveVendorAttachmentAsync(Guid id, Guid attachmentId)
        {
            try
            {
                var vendor = await vendorQuery
                    .GetQuery(new VendorQueryCriteria() { Id = id })
                    .FirstOrDefaultAsync();
                if (vendor == null)
                    return Response<IdResponseDto>.NotFoundError($"Vendor with id {id} does not exist.");

                await attachmentService.DeleteAttachmentAsync(attachmentId);

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = attachmentId });
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while deleting vendor attachments.");
            }
        }

        public async Task<Response<AttachmentDto>> DownloadVendorAttachmentFileAsync(Guid id, Guid attachmentId)
        {
            try
            {
                var vendor = await vendorQuery
                    .GetQuery(new VendorQueryCriteria() { Id = id })
                    .FirstOrDefaultAsync();
                if (vendor == null)
                    return Response<AttachmentDto>.NotFoundError($"Vendor with id {id} does not exist.");

                return await attachmentService.GetAttachmentAsync(attachmentId);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error downloading vendor attachment, Vendor Id:{id}, Attachment Id:{attachmentId}");
                return Response<AttachmentDto>.BadRequestError(
                    $"Error downloading vendor attachment with id: {attachmentId}.");
            }
        }

        public async Task<Response<AttachmentDto>> DownloadVendorAttachmentByZipAsync(Guid id)
        {
            try
            {
                var vendor = await vendorQuery
                    .GetQuery(new VendorQueryCriteria() { Id = id })
                    .FirstOrDefaultAsync();
                if (vendor == null)
                    return Response<AttachmentDto>.NotFoundError($"Vendor with id {id} does not exist.");

                return await attachmentService.DownloadAttachmentsAsync(new ()
                {
                    EntityId = id,
                    EntityType = AttachmentEntityType.Vendor,
                    FileName = $"{vendor.Name}_Attachments.zip"
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error downloading vendor attachments, Vendor Id:{id}.");
                return Response<AttachmentDto>.BadRequestError(
                    $"Error downloading vendor attachment with Vendor Id: {id}.");
            }
        }
        #endregion

        #region Helpers
        private async Task GetRelatedAttachmentsAsync(VendorDto vendor)
        {
            if (Equals(vendor.Attachments, null)) { return; }

            var attachmentResponse = await attachmentService.GetAttachmentsAsync(
                new AttachmentsCriteriaDto
                {
                    EntityId = vendor.Id,
                    EntityType = AttachmentEntityType.Vendor,
                });

            vendor.Attachments = attachmentResponse.Data;
        }

        private async Task UploadRelatedAttachmentsAsync(
            Guid vendorId,
            IEnumerable<AttachmentRequestDto> attachments)
        {
            if (attachments.IsNullOrEmpty()) { return; }

            var saveAttachments = attachments
                .Where(entity => !entity.IsExisting)
                .Select(file => new AttachmentUploadDto()
                {
                    EntityId = vendorId,
                    EntityType = AttachmentEntityType.Vendor,
                    FileName = file.FileName,
                    SavedFileName = CommonUtility.AddTimeStamp(file.FileName),
                    Content = file.HasContent ?
                        Convert.FromBase64String(file.Base64Contents) : null
                });

            if (!saveAttachments.IsNullOrEmpty())
                await attachmentService.UploadAttachmentsAsync(
                    new AttachmentUploadRequestsDto() { Attachments = saveAttachments });
        }

        private async Task SaveRelatedAttachmentsAsync(
            Vendor vendor,
            IEnumerable<AttachmentRequestDto> attachments)
        {
            // Determine removed attachments
            var allAttachments = vendor.Attachments;
            var removeAttachments = allAttachments?.Where(source => !attachments.IsNullOrEmpty() ?
                !attachments.Any(attachment => attachment.Id.HasValue ?
                        attachment.Id.Value.Equals(source.Id) : false) : true)
                .ToList();

            // Remove the attachments
            if (!removeAttachments.IsNullOrEmpty())
                foreach (var record in removeAttachments)
                    await attachmentService.DeleteAttachmentAsync(record.Id);

            await UploadRelatedAttachmentsAsync(vendor.Id, attachments);
        }

        #endregion
    }
}

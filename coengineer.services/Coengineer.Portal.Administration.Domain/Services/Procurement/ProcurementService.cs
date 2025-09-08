using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.FeatureManagement;
using Coengineer.Portal.Mailer;
using Coengineer.Portal.Mailer.Email;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Administration.Domain
{
    public class ProcurementService(
        AdministrationDbContext context,
        IMapper mapper,
        ILogger<ProcurementService> logger,

        IApprovalService approvalService,
        IAttachmentService attachmentService,
        IEmailService emailService,
        IFeatureOperation featureOperation,
        IBlobStorage blobStorage,

        IProcurementListQuery listQuery,
        IProcurementItemQuery lineItemQuery,
        IProcurementItemPatchChangesQuery lineItemPatchChangesQuery,
        IProcurementSummaryQuery summaryQuery,
        IProcurementStatusQuery statusQuery,
        IProcurementThresholdQuery thresholdQuery,

        IProcurementCreateCommand createCommand,
        IProcurementUpdateCommand updateCommand,
        IProcurementCloneCommand cloneCommand,
        IProcurementRequestorPatchCommand requestorPatchCommand,
        IProcurementLineItemCreateCommand lineItemCreateCommand,
        IProcurementLineItemUpdateCommand lineItemUpdateCommand,
        IProcurementLineItemDeleteCommand lineItemDeleteCommand,

        IProcurementVendorInvoiceQuery vendorInvoiceQuery,
        IProcurementVendorInvoiceDeleteCommand deleteVendorInvoiceQuery,
        IProcurementVendorInvoiceSaveCommand vendorInvoiceSaveCommand,

        IProcurementDocketQuery docketQuery,
        IProcurementDocketDeleteCommand deleteDocketQuery,
        IProcurementDocketSaveCommand docketSaveCommand,

        IProcurementInvoiceQuery invoiceQuery,
        IProcurementInvoiceDeleteCommand deleteInvoiceQuery,
        IProcurementInvoiceSaveCommand invoiceSaveCommand,

        IProcurementStatusHistoryCreateCommand statusHistoryCreateCommand)
        : EntityServiceBase<AdministrationDbContext>(context, context.UserContext, mapper, logger), IProcurementService
    {
        private readonly IApprovalService _approvalService = approvalService;
        private readonly IAttachmentService _attachmentService = attachmentService;
        private readonly IEmailService emailService = emailService;
        private readonly IFeatureOperation featureOperation = featureOperation;
        private readonly IBlobStorage blobStorage = blobStorage;

        private readonly IProcurementListQuery _listQuery = listQuery;
        private readonly IProcurementItemQuery _lineItemQuery = lineItemQuery;
        private readonly IProcurementItemPatchChangesQuery lineItemPatchChangesQuery = lineItemPatchChangesQuery;
        private readonly IProcurementSummaryQuery summaryQuery = summaryQuery;
        private readonly IProcurementStatusQuery statusQuery = statusQuery;
        private readonly IProcurementThresholdQuery thresholdQuery = thresholdQuery;

        private readonly IProcurementCreateCommand _createCommand = createCommand;
        private readonly IProcurementUpdateCommand _updateCommand = updateCommand;
        private readonly IProcurementCloneCommand _cloneCommand = cloneCommand;
        private readonly IProcurementRequestorPatchCommand requestorPatchCommand = requestorPatchCommand;

        private readonly IProcurementLineItemCreateCommand _lineItemCreateCommand = lineItemCreateCommand;
        private readonly IProcurementLineItemUpdateCommand _lineItemUpdateCommand = lineItemUpdateCommand;
        private readonly IProcurementLineItemDeleteCommand _lineItemDeleteCommand = lineItemDeleteCommand;

        private readonly IProcurementVendorInvoiceQuery vendorInvoiceQuery = vendorInvoiceQuery;
        private readonly IProcurementVendorInvoiceDeleteCommand deleteVendorInvoiceQuery = deleteVendorInvoiceQuery;
        private readonly IProcurementVendorInvoiceSaveCommand vendorInvoiceSaveCommand = vendorInvoiceSaveCommand;

        private readonly IProcurementDocketQuery docketQuery = docketQuery;
        private readonly IProcurementDocketDeleteCommand deleteDocketQuery = deleteDocketQuery;
        private readonly IProcurementDocketSaveCommand docketSaveCommand = docketSaveCommand;

        private readonly IProcurementInvoiceQuery invoiceQuery = invoiceQuery;
        private readonly IProcurementInvoiceDeleteCommand deleteInvoiceQuery = deleteInvoiceQuery;
        private readonly IProcurementInvoiceSaveCommand invoiceSaveCommand = invoiceSaveCommand;

        private readonly IProcurementStatusHistoryCreateCommand statusHistoryCreateCommand = statusHistoryCreateCommand;

        #region CRUD Operations

        public async Task<Response<List<ProcurementDto>>> GetProcurementsAsync(ProcurementsCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<ProcurementListCriteria>(criteria);
                var procurements = await _listQuery
                    .SetSorting(criteria.Sorting)
                    .GetQuery(listCriteria)
                    .ToListAsync();
                var totalCount = _listQuery.GetTotalCount();

                return Response<List<ProcurementDto>>.Success(procurements, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ProcurementDto>>.BadRequestError(
                    $"Error while retrieving procurements.");
            }
        }

        public async Task<Response<List<ProcurementDetailSummaryDto>>> GetProcurementSummariesAsync(ProcurementsCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<ProcurementSummaryQueryFilter>(criteria);

                var procurements = await summaryQuery
                    .SetSorting(criteria.Sorting)
                    .GetQuery(listCriteria)
                    .ToListAsync();

                var totalCount = summaryQuery.GetTotalCount();

                return Response<List<ProcurementDetailSummaryDto>>.Success(procurements, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ProcurementDetailSummaryDto>>.BadRequestError(
                    $"Error while retrieving procurements.");
            }
        }

        public async Task<Response<ProcurementDto>> GetProcurementAsync(Guid id, bool downloadAttachment = true)
        {
            try
            {
                var procurement = await _listQuery
                    .GetQuery(new ProcurementListCriteria() { Id = id, IncludeDetails = true })
                    .FirstOrDefaultAsync();
                if (procurement == null)
                {
                    Logger.LogError("Procurement with ID: {id} is not found. Please try again.", id);
                    return Response<ProcurementDto>.NotFoundError(
                        $"Procurement with id {id} is not found.");
                }

                if (downloadAttachment)
                    await GetRelatedAttachmentsAsync(procurement);

                return Response<ProcurementDto>.Success(procurement);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<ProcurementDto>.BadRequestError(
                    $"Error while retrieving procurement with id {id}.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateProcurementAsync(
            ProcurementCreateDto createPayload)
        {
            try
            {
                var validationErrors = ValidateProperties(createPayload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<ProcurementCreateCommandModel>(createPayload);
                await _createCommand.ExecuteAsync(commandModel);

                var entityResult = _createCommand.GetResult();

                // Dispatch Draft Approval History
                await _approvalService.DispatchApprovalActionAsync(
                    ApprovalActionRequestDto.CreateDraftRequest(
                        UserContext.UserId,
                        entityResult.Id,
                        entityResult.EntityId,
                        EntityType.Procurement));

                // Upload Attachments
                await UploadRelatedAttachmentsAsync(entityResult, createPayload.Attachments);

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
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
                    $"Error while creating procurement.");
            }
        }

        public async Task<Response<IdResponseDto>> UpdateProcurementAsync(
            Guid id,
            ProcurementUpdateDto updatePayload)
        {
            try
            {
                var validationErrors = ValidateProperties(updatePayload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<ProcurementUpdateCommandModel>(updatePayload);
                commandModel.ProcurementId = id;
                await _updateCommand.ExecuteAsync(commandModel);

                var entityResult = _updateCommand.GetResult();

                // Dispatch Draft Approval History
                await _approvalService.DispatchApprovalActionAsync(
                    ApprovalActionRequestDto.CreateDraftRequest(
                        UserContext.UserId,
                        entityResult.Id,
                        entityResult.EntityId,
                        EntityType.Procurement));

                // Upload Attachments
                await SaveRelatedAttachmentsAsync(entityResult, updatePayload.Attachments);

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating procurement with id: {id}.");
            }
        }

        public async Task<Response<IdResponseDto>> PatchProcurementAsync(Guid id, ProcurementPatchDto patch)
        {
            try
            {
                var validationErrors = ValidateProperties(patch);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var patchResult = await ApplyPatchAsync<Procurement>(id, patch);

                await requestorPatchCommand.ExecuteAsync(new ProcurementRequestorPatchCommandModel
                {
                    ProcurementId = id,
                    RequestorUserIds = patch.RequestorUserIds
                });
                var procurement = requestorPatchCommand.GetResult();

                // Update Procurement Status
                if (patch.ProcurementStatus.HasValue &&
                    procurement.ProcurementStatus != patch.ProcurementStatus.Value)
                {
                    await statusHistoryCreateCommand.ExecuteAsync(new()
                    {
                        ProcurementId = id,
                        Status = patch.ProcurementStatus.Value,
                        Type = CreationType.Manual
                    });
                }

                return patchResult;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while patching procurement with id: {id}.");
            }
        }

        public async Task<Response<IdResponseDto>> CloneProcurementAsync(Guid id)
        {
            try
            {
                var commandModel = new ProcurementCloneCommandModel() { Id = id };
                await _cloneCommand.ExecuteAsync(commandModel);

                var entityResult = _cloneCommand.GetResult();

                // Dispatch Draft Approval History
                await _approvalService.DispatchApprovalActionAsync(
                    ApprovalActionRequestDto.CreateDraftRequest(
                        UserContext.UserId,
                        entityResult.Id,
                        entityResult.EntityId,
                        EntityType.Procurement));

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while cloning procurement with id: {id}.");
            }
        }

        public async Task<Response<ProcurementDetailSummaryDto>> GetProcurementDetailSummaryAsync(Guid id)
        {
            try
            {
                var detailSummary = await summaryQuery
                   .GetQuery(new ProcurementSummaryQueryFilter { ProcurementId = id })
                   .FirstOrDefaultAsync();
                if (detailSummary == null)
                {
                    Logger.LogError($"Procurement with ID: {id} is not found.");
                    return Response<ProcurementDetailSummaryDto>.NotFoundError(
                        $"Procurement with id {id} is not found.");
                }

                return Response<ProcurementDetailSummaryDto>.Success(detailSummary);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error on obtaining procurement summary, ProcurementId:{id}");
                return Response<ProcurementDetailSummaryDto>.BadRequestError(
                    $"Error on obtaining procurement summary with id: {id}.");
            }
        }

        public async Task<Response<EntityThresholdDto>> CheckProcumentThresholdAsync(Guid id)
        {
            try
            {
                var procurementThresholdInfo = await thresholdQuery
                   .GetQuery(new() { ProcurementId = id })
                   .FirstOrDefaultAsync();
                if (procurementThresholdInfo == null)
                {
                    Logger.LogError($"Procurement with ID: {id} is not found.");
                    return Response<EntityThresholdDto>.NotFoundError(
                        $"Procurement with id {id} is not found.");
                }

                return Response<EntityThresholdDto>.Success(procurementThresholdInfo);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error on obtaining procurement threshold, ProcurementId:{id}");
                return Response<EntityThresholdDto>.BadRequestError(
                    $"Error on obtaining procurement threshold with id: {id}.");
            }
        }
        #endregion

        #region Line Items

        public async Task<Response<List<ProcurementLineItemDto>>> GetProcurementLineItemsAsync(Guid procurementId)
        {
            try
            {
                var criteria = new ProcurementItemListCriteria { ProcurementId = procurementId };
                var procurements = await Task.Run(() => _lineItemQuery
                    .GetQuery(criteria).ToList());
                var totalCount = _lineItemQuery.GetTotalCount();

                return Response<List<ProcurementLineItemDto>>.Success(procurements, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ProcurementLineItemDto>>.BadRequestError(
                    $"Error while retrieving procurement line items.");
            }
        }

        public async Task<Response<ProcurementLineItemDto>> GetProcurementLineItemAsync(
            Guid procurementId,
            Guid lineItemId)
        {
            try
            {
                var criteria = new ProcurementItemListCriteria { Id = lineItemId, ProcurementId = procurementId };
                var lineItem = await _lineItemQuery
                    .GetQuery(criteria).FirstOrDefaultAsync();
                if (lineItem == null)
                {
                    Logger.LogError("Procurement line item with ID: {lineItemId} is not found.", lineItemId);
                    return Response<ProcurementLineItemDto>.NotFoundError(
                        $"Procurement line item with id {lineItemId} is not found.");
                }

                return Response<ProcurementLineItemDto>.Success(lineItem);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<ProcurementLineItemDto>.BadRequestError(
                    $"Error while updating procurement line item with id: {lineItemId}.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateProcurementLineItemAsync(
            Guid procurementId,
            ProcurementLineItemSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<ProcurementLineItemCreateCommandModel>(payload);
                commandModel.ProcurementId = procurementId;

                await _lineItemCreateCommand.ExecuteAsync(commandModel);

                var entityResult = _lineItemCreateCommand.GetResult();
                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating procurement line item.");
            }
        }

        public async Task<Response<IdResponseDto>> UpdateProcurementLineItemAsync(
            Guid procurementId,
            Guid lineItemId,
            ProcurementLineItemSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<ProcurementLineItemUpdateCommandModel>(payload);
                commandModel.ProcurementLineItemId = lineItemId;

                await _lineItemUpdateCommand.ExecuteAsync(commandModel);

                var entityResult = _lineItemUpdateCommand.GetResult();

                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating procurement line item with id: {lineItemId}");
            }
        }

        public async Task<Response<IdResponseDto>> PatchProcurementLineItemAsync(
            Guid procurementId,
            Guid lineItemId,
            ProcurementLineItemPatchDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                // Obtain previous data before change
                var lineItemResponse = await GetProcurementLineItemAsync(procurementId, lineItemId);
                if (!lineItemResponse.Succeeded)
                {
                    return Response<IdResponseDto>.NotFoundError(lineItemResponse.Errors.FirstOrDefault().Message);
                }

                var resultResponse = await ApplyPatchAsync<ProcurementLineItem>(lineItemId, payload);

                await SendNotification(lineItemResponse.Data);

                await CheckLineItemAndUpdateToDelivered(procurementId);

                return resultResponse;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating procurement line item with id: {lineItemId}");
            }
        }

        public async Task<Response<bool>> DeleteProcurementLineItemAsync(Guid procurementId, Guid id)
        {
            try
            {
                var commandModel = new ProcurementLineItemDeleteCommandModel() { ProcurementLineItemId = id };
                await _lineItemDeleteCommand.ExecuteAsync(commandModel);

                return Response<bool>.Success(true);
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.Message);
                return Response<bool>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<bool>.BadRequestError(
                    $"Error while deleting procurement line item with id: {id}.");
            }
        }
        #endregion

        #region Procurement Attachments Download
        public async Task<Response<AttachmentDto>> GetProcurementAttachmentsByZipAsync(Guid id)
        {
            try
            {
                var procurement = await _listQuery
                   .GetQuery(new ProcurementListCriteria() { Id = id })
                   .FirstOrDefaultAsync();
                if (procurement == null)
                {
                    Logger.LogError($"Procurement with ID: {id} is not found.");
                    return Response<AttachmentDto>.NotFoundError(
                        $"Procurement with id {id} is not found.");
                }

                return await _attachmentService.DownloadAttachmentsAsync(new DownloadZipAttachmentsCriteriaDto
                {
                    FileName = procurement.OrderNo,
                    EntityId = procurement.Id,
                    EntityType = AttachmentEntityType.Procurement
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error downloading attachments, ProcurementId:{id}");
                return Response<AttachmentDto>.BadRequestError(
                    $"Error downloading attachments with id: {id}.");
            }
        }
        #endregion

        #region Vendor Invoices
        public async Task<Response<List<ProcurementVendorInvoiceDto>>> GetProcurementVendorInvoicesAsync(Guid id)
        {
            try
            {
                var vendorInvoices = await vendorInvoiceQuery
                   .GetQuery(new ProcurementVendorInvoiceCriteria { ProcurementId = id })
                   .ToListAsync();
                var totalCount = vendorInvoiceQuery.GetTotalCount();

                foreach (var invoices in vendorInvoices)
                {
                    var storageData = await blobStorage.GetContentAsync(new()
                    {
                        Name = invoices.SavedFileName,
                        EntityType = AttachmentEntityType.ProcurementVendorInvoice

                    });
                    var base64content = (storageData != null && storageData.Length > 0) ?
                        Convert.ToBase64String(storageData) : null;
                    invoices.Content = base64content;
                }

                return Response<List<ProcurementVendorInvoiceDto>>.Success(vendorInvoices);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error on obtaining procurement summary, ProcurementId:{id}");
                return Response<List<ProcurementVendorInvoiceDto>>.BadRequestError(
                    $"Error on obtaining procurement summary with id: {id}.");
            }
        }

        public async Task<Response<IdsResponseDto>> UploadProcurementVendorInvoiceAsync(
            Guid id,
            AttachmentRequestsDto payload)
        {
            try
            {
                var idsResponse = new List<IdResponseDto>();
                foreach (var attachment in payload.Attachments)
                {
                    var content = attachment.HasContent ?
                        Convert.FromBase64String(attachment.Base64Contents) : null;

                    // Upload the attachment to the cloud and get the associated url for it
                    var filename = CommonUtility.AddTimeStamp(attachment.FileName);
                    var storageInfo = await blobStorage.UploadAsync(new BlobStorageFile
                    {
                        Name = filename,
                        EntityType = AttachmentEntityType.ProcurementVendorInvoice
                    }, content);

                    var commandModel = Mapper.Map<ProcurementVendorInvoiceSaveCommandModel>(attachment);
                    commandModel.ProcurementId = id;
                    commandModel.FileUrl = storageInfo.FileUrl;
                    commandModel.SavedFileName = filename;
                    await vendorInvoiceSaveCommand.ExecuteAsync(commandModel);

                    idsResponse.Add(vendorInvoiceSaveCommand.GetResult());
                }

                var procurement = await _listQuery
                    .GetQuery(new ProcurementListCriteria() { Id = id, IncludeDetails = true })
                    .FirstOrDefaultAsync();

                // Update Procurement to Billed
                if (procurement.ProcurementStatus != ProcurementStatus.Billed)
                {
                    await statusHistoryCreateCommand.ExecuteAsync(new()
                    {
                        ProcurementId = id,
                        Status = ProcurementStatus.Billed,
                        Remarks = "Uploaded a Vendor Invoice, updating status to billed.",
                        Type = CreationType.Automatic
                    });
                }

                return Response<IdsResponseDto>.Success(new IdsResponseDto() { Ids = idsResponse.Select(i => i.Id).ToList() });
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.ErrorMessage);
                return Response<IdsResponseDto>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdsResponseDto>.BadRequestError(
                    $"Error while uploading procurement vendor invoices.");
            }
        }

        public async Task<Response<IdResponseDto>> RemoveProcurementVendorInvoiceAsync(Guid id, Guid invoiceId)
        {
            try
            {
                var vendorInvoice = await vendorInvoiceQuery
                    .GetQuery(new ProcurementVendorInvoiceCriteria { Id = invoiceId, ProcurementId = id })
                    .FirstOrDefaultAsync();

                // Delete the data from CDN Storage
                var deleteResult = await blobStorage.DeleteAsync(new()
                {
                    Name = vendorInvoice.SavedFileName,
                    EntityType = AttachmentEntityType.ProcurementVendorInvoice
                });

                var commandModel = new ProcurementVendorInvoiceDeleteModel() { VendorInvoiceId = invoiceId };
                await deleteVendorInvoiceQuery.ExecuteAsync(commandModel);

                return Response<IdResponseDto>.Success(new IdResponseDto { Id = invoiceId });
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.Message);
                return Response<IdResponseDto>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while deleting procurement vendor invoice with id: {id}.");
            }
        }

        public async Task<Response<AttachmentDto>> GetProcurementVendorInvoiceFileAsync(Guid id, Guid invoiceId)
        {
            try
            {
                var vendorInvoice = await vendorInvoiceQuery
                   .GetQuery(new ProcurementVendorInvoiceCriteria { ProcurementId = id, Id = invoiceId })
                   .FirstOrDefaultAsync();
                var totalCount = vendorInvoiceQuery.GetTotalCount();
                if (vendorInvoice == null)
                {
                    Logger.LogError($"Error getting procurement vendor invoices, ProcurementId:{id}");
                    return Response<AttachmentDto>.NotFoundError(
                        $"Vendor Invoices with procurement id: {id} are not found.");
                }

                var storageData = await blobStorage.GetContentAsync(new()
                {
                    Name = vendorInvoice.SavedFileName,
                    EntityType = AttachmentEntityType.ProcurementVendorInvoice

                });
                var base64content = (storageData != null && storageData.Length > 0) ?
                    Convert.ToBase64String(storageData) : null;
                vendorInvoice.Content = base64content;

                return Response<AttachmentDto>.Success(new AttachmentDto
                {
                    FileName = vendorInvoice.FileName,
                    Content = vendorInvoice.Content,
                    EntityId = vendorInvoice.ProcurementId,
                    SavedFileName = vendorInvoice.SavedFileName
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error downloading procurement vendor invoice, ProcurementId:{id}, VendorInvoiceId:{invoiceId}");
                return Response<AttachmentDto>.BadRequestError(
                    $"Error downloading procurement vendor invoice with id: {invoiceId}.");
            }
        }

        public async Task<Response<AttachmentDto>> GetProcurementVendorInvoicesByZipAsync(Guid id)
        {
            try
            {
                var procurement = await _listQuery
                    .GetQuery(new ProcurementListCriteria() { Id = id, IncludeDetails = true })
                    .FirstOrDefaultAsync();
                if (procurement == null)
                {
                    Logger.LogError($"Procurement with ID: {id} is not found.");
                    return Response<AttachmentDto>.NotFoundError(
                        $"Procurement with id {id} is not found.");
                }
                if (procurement.VendorInvoices.IsNullOrEmpty())
                {
                    Logger.LogError($"Error getting procurement vendor invoices, ProcurementId:{id}");
                    return Response<AttachmentDto>.NotFoundError(
                        $"Vendor Invoices with procurement id: {id} are not found.");
                }

                foreach (var vendorInvoice in procurement.VendorInvoices)
                {
                    var storageData = await blobStorage.GetContentAsync(new()
                    {
                        Name = vendorInvoice.SavedFileName,
                        EntityType = AttachmentEntityType.ProcurementVendorInvoice

                    });
                    var base64content = (storageData != null && storageData.Length > 0) ?
                        Convert.ToBase64String(storageData) : null;
                    vendorInvoice.Content = base64content;
                }

                using (var memoryStream = new MemoryStream())
                {
                    using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                    {
                        foreach (var attachment in procurement.VendorInvoices)
                        {
                            var fileInArchive = archive.CreateEntry(attachment.FileName, CompressionLevel.Optimal);
                            using var entryStream = fileInArchive.Open();
                            using (var fileToCompressStream = new MemoryStream(Convert.FromBase64String(attachment.Content)))
                            {
                                fileToCompressStream.CopyTo(entryStream);
                            }
                        }
                    }

                    return Response<AttachmentDto>.Success(new AttachmentDto
                    {
                        FileName = CommonUtility.AddTimeStamp($"{procurement.OrderNo}_VendorInvoices.zip"),
                        Content = Convert.ToBase64String(memoryStream.ToArray()),
                        EntityId = procurement.Id,
                    });
                }
                ;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error downloading procurement vendor invoices, ProcurementId:{id}");
                return Response<AttachmentDto>.BadRequestError(
                    $"Error downloading downloading procurement vendor invoices with procurement id: {id}.");
            }
        }
        #endregion

        #region Dockets
        public async Task<Response<List<ProcurementDocketDto>>> GetProcurementDocketsAsync(Guid id)
        {
            try
            {
                var dockets = await docketQuery
                   .GetQuery(new ProcurementDocketCriteria { ProcurementId = id })
                   .ToListAsync();
                var totalCount = docketQuery.GetTotalCount();

                foreach (var docket in dockets)
                {
                    var storageData = await blobStorage.GetContentAsync(new()
                    {
                        Name = docket.SavedFileName,
                        EntityType = AttachmentEntityType.ProcurementDocket

                    });
                    var base64content = (storageData != null && storageData.Length > 0) ?
                        Convert.ToBase64String(storageData) : null;
                    docket.Content = base64content;
                }

                return Response<List<ProcurementDocketDto>>.Success(dockets, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error on obtaining procurement docket, ProcurementId:{id}");
                return Response<List<ProcurementDocketDto>>.BadRequestError(
                    $"Error on obtaining procurement docket with id: {id}.");
            }
        }

        public async Task<Response<IdsResponseDto>> UploadProcurementDocketAsync(
            Guid id,
            AttachmentRequestsDto payload)
        {
            try
            {
                var idsResponse = new List<IdResponseDto>();
                foreach (var attachment in payload.Attachments)
                {
                    var content = attachment.HasContent ?
                        Convert.FromBase64String(attachment.Base64Contents) : null;

                    // Upload the attachment to the cloud and get the associated url for it
                    var filename = CommonUtility.AddTimeStamp(attachment.FileName);
                    var storageInfo = await blobStorage.UploadAsync(new BlobStorageFile
                    {
                        Name = filename,
                        EntityType = AttachmentEntityType.ProcurementDocket
                    }, content);

                    var commandModel = Mapper.Map<ProcurementDocketSaveCommandModel>(attachment);
                    commandModel.ProcurementId = id;
                    commandModel.FileUrl = storageInfo.FileUrl;
                    commandModel.SavedFileName = filename;
                    await docketSaveCommand.ExecuteAsync(commandModel);

                    idsResponse.Add(docketSaveCommand.GetResult());
                }

                return Response<IdsResponseDto>.Success(new() { Ids = idsResponse.Select(i => i.Id).ToList() });
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.ErrorMessage);
                return Response<IdsResponseDto>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdsResponseDto>.BadRequestError(
                    $"Error while uploading procurement dockets.");
            }
        }

        public async Task<Response<IdResponseDto>> RemoveProcurementDocketAsync(Guid id, Guid docketId)
        {
            try
            {
                var docket = await docketQuery
                    .GetQuery(new() { Id = docketId, ProcurementId = id })
                    .FirstOrDefaultAsync();

                // Delete the data from CDN Storage
                var deleteResult = await blobStorage.DeleteAsync(new()
                {
                    Name = docket.SavedFileName,
                    EntityType = AttachmentEntityType.ProcurementDocket
                });

                var commandModel = new ProcurementDocketDeleteModel() { ProcurementDocketId = docketId };
                await deleteDocketQuery.ExecuteAsync(commandModel);

                return Response<IdResponseDto>.Success(new IdResponseDto { Id = docketId });
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.Message);
                return Response<IdResponseDto>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while deleting procurement docket with id: {id}.");
            }
        }

        public async Task<Response<AttachmentDto>> GetProcurementDocketFileAsync(Guid id, Guid invoiceId)
        {
            try
            {
                var docket = await docketQuery
                   .GetQuery(new() { ProcurementId = id, Id = invoiceId })
                   .FirstOrDefaultAsync();
                if (docket == null)
                {
                    Logger.LogError($"Error getting procurement docket, ProcurementId:{id}");
                    return Response<AttachmentDto>.NotFoundError(
                        $"Docket with procurement id: {id} are not found.");
                }

                var storageData = await blobStorage.GetContentAsync(new()
                {
                    Name = docket.SavedFileName,
                    EntityType = AttachmentEntityType.ProcurementDocket

                });
                var base64content = (storageData != null && storageData.Length > 0) ?
                    Convert.ToBase64String(storageData) : null;
                docket.Content = base64content;

                return Response<AttachmentDto>.Success(new AttachmentDto
                {
                    FileName = docket.FileName,
                    Content = docket.Content,
                    EntityId = docket.ProcurementId,
                    SavedFileName = docket.SavedFileName
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error downloading procurement docket, ProcurementId:{id}, VendorInvoiceId:{invoiceId}");
                return Response<AttachmentDto>.BadRequestError(
                    $"Error downloading procurement docket with id: {invoiceId}.");
            }
        }

        public async Task<Response<AttachmentDto>> GetProcurementDocketsByZipAsync(Guid id)
        {
            try
            {
                var procurement = await _listQuery
                    .GetQuery(new ProcurementListCriteria() { Id = id, IncludeDetails = true })
                    .FirstOrDefaultAsync();
                if (procurement == null)
                {
                    Logger.LogError($"Procurement with ID: {id} is not found.");
                    return Response<AttachmentDto>.NotFoundError(
                        $"Procurement with id {id} is not found.");
                }
                if (procurement.Dockets.IsNullOrEmpty())
                {
                    Logger.LogError($"Error getting procurement dockets, ProcurementId:{id}");
                    return Response<AttachmentDto>.NotFoundError(
                        $"Dockets with procurement id: {id} are not found.");
                }

                foreach (var docket in procurement.Dockets)
                {
                    var storageData = await blobStorage.GetContentAsync(new()
                    {
                        Name = docket.SavedFileName,
                        EntityType = AttachmentEntityType.ProcurementDocket

                    });
                    var base64content = (storageData != null && storageData.Length > 0) ?
                        Convert.ToBase64String(storageData) : null;
                    docket.Content = base64content;
                }

                using (var memoryStream = new MemoryStream())
                {
                    using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                    {
                        foreach (var attachment in procurement.Dockets)
                        {
                            var fileInArchive = archive.CreateEntry(attachment.FileName, CompressionLevel.Optimal);
                            using var entryStream = fileInArchive.Open();
                            using (var fileToCompressStream = new MemoryStream(Convert.FromBase64String(attachment.Content)))
                            {
                                fileToCompressStream.CopyTo(entryStream);
                            }
                        }
                    }

                    return Response<AttachmentDto>.Success(new AttachmentDto
                    {
                        FileName = CommonUtility.AddTimeStamp($"{procurement.OrderNo}_Dockets.zip"),
                        Content = Convert.ToBase64String(memoryStream.ToArray()),
                        EntityId = procurement.Id,
                    });
                }
                ;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error downloading procurement dockets, ProcurementId:{id}");
                return Response<AttachmentDto>.BadRequestError(
                    $"Error downloading downloading procurement dockets with procurement id: {id}.");
            }
        }
        #endregion

        #region Invoices
        public async Task<Response<List<ProcurementInvoiceDto>>> GetProcurementInvoicesAsync(Guid id)
        {
            try
            {
                var invoices = await invoiceQuery
                   .GetQuery(new() { ProcurementId = id })
                   .ToListAsync();
                var totalCount = invoiceQuery.GetTotalCount();

                foreach (var invoice in invoices)
                {
                    var storageData = await blobStorage.GetContentAsync(new()
                    {
                        Name = invoice.SavedFileName,
                        EntityType = AttachmentEntityType.ProcurementInvoice

                    });
                    var base64content = (storageData != null && storageData.Length > 0) ?
                        Convert.ToBase64String(storageData) : null;
                    invoice.Content = base64content;
                }

                return Response<List<ProcurementInvoiceDto>>.Success(invoices);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error on obtaining procurement invoices, ProcurementId:{id}");
                return Response<List<ProcurementInvoiceDto>>.BadRequestError(
                    $"Error on obtaining procurement invoices with id: {id}.");
            }
        }

        public async Task<Response<IdsResponseDto>> UploadProcurementInvoiceAsync(
            Guid id,
            AttachmentRequestsDto payload)
        {
            try
            {
                var idsResponse = new List<IdResponseDto>();
                foreach (var attachment in payload.Attachments)
                {
                    var content = attachment.HasContent ?
                        Convert.FromBase64String(attachment.Base64Contents) : null;

                    // Upload the attachment to the cloud and get the associated url for it
                    var filename = CommonUtility.AddTimeStamp(attachment.FileName);
                    var storageInfo = await blobStorage.UploadAsync(new BlobStorageFile
                    {
                        Name = filename,
                        EntityType = AttachmentEntityType.ProcurementInvoice
                    }, content);

                    var commandModel = Mapper.Map<ProcurementInvoiceSaveCommandModel>(attachment);
                    commandModel.ProcurementId = id;
                    commandModel.FileUrl = storageInfo.FileUrl;
                    commandModel.SavedFileName = filename;
                    await invoiceSaveCommand.ExecuteAsync(commandModel);

                    idsResponse.Add(invoiceSaveCommand.GetResult());
                }

                return Response<IdsResponseDto>.Success(new() { Ids = idsResponse.Select(i => i.Id).ToList() });
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.ErrorMessage);
                return Response<IdsResponseDto>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdsResponseDto>.BadRequestError(
                    $"Error while uploading procurement invoices.");
            }
        }

        public async Task<Response<IdResponseDto>> RemoveProcurementInvoiceAsync(Guid id, Guid invoiceId)
        {
            try
            {
                var invoice = await invoiceQuery
                    .GetQuery(new() { Id = invoiceId, ProcurementId = id })
                    .FirstOrDefaultAsync();

                // Delete the data from CDN Storage
                var deleteResult = await blobStorage.DeleteAsync(new()
                {
                    Name = invoice.SavedFileName,
                    EntityType = AttachmentEntityType.ProcurementInvoice
                });

                var commandModel = new ProcurementInvoiceDeleteModel() { ProcurementInvoiceId = invoiceId };
                await deleteInvoiceQuery.ExecuteAsync(commandModel);

                return Response<IdResponseDto>.Success(new IdResponseDto { Id = invoiceId });
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.Message);
                return Response<IdResponseDto>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while deleting procurement invoice with id: {id}.");
            }
        }

        public async Task<Response<AttachmentDto>> GetProcurementInvoiceFileAsync(Guid id, Guid invoiceId)
        {
            try
            {
                var invoice = await invoiceQuery
                   .GetQuery(new() { ProcurementId = id, Id = invoiceId })
                   .FirstOrDefaultAsync();
                var totalCount = invoiceQuery.GetTotalCount();
                if (invoice == null)
                {
                    Logger.LogError($"Error getting procurement invoices, ProcurementId:{id}");
                    return Response<AttachmentDto>.NotFoundError(
                        $"Invoices with procurement id: {id} are not found.");
                }

                var storageData = await blobStorage.GetContentAsync(new()
                {
                    Name = invoice.SavedFileName,
                    EntityType = AttachmentEntityType.ProcurementInvoice

                });
                var base64content = (storageData != null && storageData.Length > 0) ?
                    Convert.ToBase64String(storageData) : null;
                invoice.Content = base64content;

                return Response<AttachmentDto>.Success(new AttachmentDto
                {
                    FileName = invoice.FileName,
                    Content = invoice.Content,
                    EntityId = invoice.ProcurementId,
                    SavedFileName = invoice.SavedFileName
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error downloading procurement invoice, ProcurementId:{id}, VendorInvoiceId:{invoiceId}");
                return Response<AttachmentDto>.BadRequestError(
                    $"Error downloading procurement invoice with id: {invoiceId}.");
            }
        }

        public async Task<Response<AttachmentDto>> GetProcurementInvoicesByZipAsync(Guid id)
        {
            try
            {
                var procurement = await _listQuery
                    .GetQuery(new ProcurementListCriteria() { Id = id, IncludeDetails = true })
                    .FirstOrDefaultAsync();
                if (procurement == null)
                {
                    Logger.LogError($"Procurement with ID: {id} is not found.");
                    return Response<AttachmentDto>.NotFoundError(
                        $"Procurement with id {id} is not found.");
                }
                if (procurement.Invoices.IsNullOrEmpty())
                {
                    Logger.LogError($"Error getting procurement vendor invoices, ProcurementId:{id}");
                    return Response<AttachmentDto>.NotFoundError(
                        $"Vendor Invoices with procurement id: {id} are not found.");
                }

                foreach (var invoice in procurement.Invoices)
                {
                    var storageData = await blobStorage.GetContentAsync(new()
                    {
                        Name = invoice.SavedFileName,
                        EntityType = AttachmentEntityType.ProcurementInvoice

                    });
                    var base64content = (storageData != null && storageData.Length > 0) ?
                        Convert.ToBase64String(storageData) : null;
                    invoice.Content = base64content;
                }

                using (var memoryStream = new MemoryStream())
                {
                    using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                    {
                        foreach (var attachment in procurement.Invoices)
                        {
                            var fileInArchive = archive.CreateEntry(attachment.FileName, CompressionLevel.Optimal);
                            using var entryStream = fileInArchive.Open();
                            using (var fileToCompressStream = new MemoryStream(Convert.FromBase64String(attachment.Content)))
                            {
                                fileToCompressStream.CopyTo(entryStream);
                            }
                        }
                    }

                    return Response<AttachmentDto>.Success(new AttachmentDto
                    {
                        FileName = CommonUtility.AddTimeStamp($"{procurement.OrderNo}_Invoices.zip"),
                        Content = Convert.ToBase64String(memoryStream.ToArray()),
                        EntityId = procurement.Id,
                    });
                }
                ;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error downloading procurement invoices, ProcurementId:{id}");
                return Response<AttachmentDto>.BadRequestError(
                    $"Error downloading procurement invoices with procurement id: {id}.");
            }
        }
        #endregion

        #region Private Methods
        private async Task SendNotification(ProcurementLineItemDto beforeChangeLineItem)
        {
            // Get Changes on Patch
            var patchChanges = lineItemPatchChangesQuery
                .GetQuery(new ProcurementItemPatchChangesQueryFilter { BeforeChangeLineItemData = beforeChangeLineItem })
                .FirstOrDefault();

            // If status is changed
            if (patchChanges.IsStatusChanged && !patchChanges.NotificationEmails.IsNullOrEmpty())
            {
                // Check feature flag enable_procurement_item_notification
                var featureFlags = await featureOperation.GetEnabledFeaturesAsync(UserContext.Email);
                if (featureFlags.Any(flag => flag == "enable_procurement_item_notification"))
                {
                    var updateContentList = new Dictionary<string, string>
                        {
                            { "order_no", patchChanges.OrderNo },
                            { "supplier_name", patchChanges.SupplierName },
                            { "po_description", patchChanges.Description },
                            { "code", patchChanges.LineItem.Code },
                            { "item_description", patchChanges.LineItem.Description },
                            { "allocation", patchChanges.LineItem.AccountAllocation.ToFormattedString()},
                            { "quantity", patchChanges.LineItem.Quantity.ToString()},
                            { "unit_price", patchChanges.LineItem.UnitPrice.ToString("F")},
                            { "amount", patchChanges.LineItem.TotalAmount.ToString("F")},
                            { "status", patchChanges.LineItem.Status.ToString() },
                            { "processed_by", UserContext.FullName},
                            { "currency_code", patchChanges.CurrencyCode }
                        };

                    // [Portal] (PO/Reference) - Title/Brief Description (max 20 chars) or PO-Item
                    var emailSubject = new StringBuilder();
                    emailSubject.AppendFormat("[{0}] ({1}) - {2}",
                        ApiConstants.EmailSubjectPortal,
                        patchChanges.OrderNo,
                        patchChanges.LineItem.Description);

                    var updateStatus = new EmailMessage(
                        EmailType.ProcurementStatus,
                        patchChanges.NotificationEmails,
                        emailSubject.ToString(),
                        updateContentList, null);

                    // Send Notification Update to subscribe users
                    await emailService.SendEmailAsync(updateStatus);
                }
            }
        }

        private async Task CheckLineItemAndUpdateToDelivered(Guid procurementId)
        {
            try
            {
                // Get data of procurement with regards to status
                var procurement = await statusQuery
                    .GetQuery(new ProcurementStatusCriteria() { Id = procurementId })
                    .FirstOrDefaultAsync();
                if (procurement == null)
                {
                    Logger.LogError($"Procurement with ID: {procurementId} is not found under CheckLineItemAndUpdateToDelivered method.");
                    return;
                }

                // Don't update when approval status is not approved, no line items or a line item not yet received
                if (procurement.ApprovalStatus != ApprovalStatus.Approved ||
                    procurement.LineItems.IsNullOrEmpty() ||
                    procurement.LineItems.Any(item => item.Status == DeliveryStatus.Draft || item.Status == DeliveryStatus.None))
                {
                    return;
                }

                // Update Procurement status to Delivered when deliveres status is not yet existing
                if (procurement.StatusHistories.IsNullOrEmpty() ||
                    !procurement.StatusHistories.Any(p => p.Status == ProcurementStatus.Delivered))
                {
                    await statusHistoryCreateCommand.ExecuteAsync(new()
                    {
                        ProcurementId = procurementId,
                        Status = ProcurementStatus.Delivered,
                        Remarks = "All Items have been received.",
                        Type = CreationType.Automatic
                    });
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error on updating procurement status to delivered, ProcurementId:{procurementId}");
            }
        }
        #endregion

        #region Helpers
        private async Task GetRelatedAttachmentsAsync(ProcurementDto procurement)
        {
            if (Equals(procurement.Attachments, null)) { return; }

            var attachmentResponse = await _attachmentService.GetAttachmentsAsync(
                new AttachmentsCriteriaDto
                {
                    EntityId = procurement.Id,
                    EntityType = AttachmentEntityType.Procurement,
                });

            procurement.Attachments = attachmentResponse.Data;
        }

        private async Task UploadRelatedAttachmentsAsync(
            Procurement procurement,
            IEnumerable<AttachmentRequestDto> attachments)
        {
            if (attachments.IsNullOrEmpty()) { return; }

            var saveAttachments = attachments
                .Where(entity => !entity.IsExisting)
                .Select(file => new AttachmentUploadDto()
                {
                    EntityId = procurement.Id,
                    EntityType = AttachmentEntityType.Procurement,
                    FileName = file.FileName,
                    SavedFileName = CommonUtility.AddTimeStamp(file.FileName),
                    Content = file.HasContent ?
                        Convert.FromBase64String(file.Base64Contents) : null
                });

            if (!saveAttachments.IsNullOrEmpty())
                await _attachmentService.UploadAttachmentsAsync(
                    new AttachmentUploadRequestsDto() { Attachments = saveAttachments });
        }

        private async Task SaveRelatedAttachmentsAsync(
            Procurement procurement,
            IEnumerable<AttachmentRequestDto> attachments)
        {
            // Determine removed attachments
            var allAttachments = procurement.Attachments;
            var removeAttachments = allAttachments?.Where(source => !attachments.IsNullOrEmpty() ?
                !attachments.Any(attachment => attachment.Id.HasValue ?
                        attachment.Id.Value.Equals(source.Id) : false) : true)
                .ToList();

            // Remove the attachments
            if (!removeAttachments.IsNullOrEmpty())
                foreach (var record in removeAttachments)
                    await _attachmentService.DeleteAttachmentAsync(record.Id);

            await UploadRelatedAttachmentsAsync(procurement, attachments);
        }

        #endregion
    }
}

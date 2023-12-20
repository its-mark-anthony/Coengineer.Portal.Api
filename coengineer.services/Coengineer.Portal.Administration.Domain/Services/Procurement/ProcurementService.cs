using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.FeatureManagement;
using Coengineer.Portal.Mailer;
using Coengineer.Portal.Mailer.Email;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public class ProcurementService
        : EntityServiceBase<AdministrationDbContext>, IProcurementService
    {
        private readonly IApprovalService _approvalService;
        private readonly IAttachmentService _attachmentService;
        private readonly IEmailService emailService;
        private readonly IFeatureOperation featureOperation;

        private readonly IProcurementListQuery _listQuery;
        private readonly IProcurementItemQuery _lineItemQuery;
        private readonly IProcurementItemPatchChangesQuery lineItemPatchChangesQuery;

        private readonly IProcurementCreateCommand _createCommand;
        private readonly IProcurementUpdateCommand _updateCommand;
        private readonly IProcurementCloneCommand _cloneCommand;
        private readonly IProcurementRequestorPatchCommand requestorPatchCommand;

        private readonly IProcurementLineItemCreateCommand _lineItemCreateCommand;
        private readonly IProcurementLineItemUpdateCommand _lineItemUpdateCommand;
        private readonly IProcurementLineItemDeleteCommand _lineItemDeleteCommand;

        public ProcurementService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<ProcurementService> logger,

            IApprovalService approvalService,
            IAttachmentService attachmentService,
            IEmailService emailService,
            IFeatureOperation featureOperation,

            IProcurementListQuery listQuery,
            IProcurementItemQuery lineItemQuery,
            IProcurementItemPatchChangesQuery lineItemPatchChangesQuery,

            IProcurementCreateCommand createCommand,
            IProcurementUpdateCommand updateCommand,
            IProcurementCloneCommand cloneCommand,
            IProcurementRequestorPatchCommand requestorPatchCommand,
            IProcurementLineItemCreateCommand lineItemCreateCommand,
            IProcurementLineItemUpdateCommand lineItemUpdateCommand,
            IProcurementLineItemDeleteCommand lineItemDeleteCommand)
            : base(context, context.UserContext, mapper, logger)
        {
            _approvalService = approvalService;
            _attachmentService = attachmentService;
            this.emailService = emailService;
            this.featureOperation = featureOperation;

            _listQuery = listQuery;
            _lineItemQuery = lineItemQuery;
            this.lineItemPatchChangesQuery = lineItemPatchChangesQuery;

            _createCommand = createCommand;
            _updateCommand = updateCommand;
            _cloneCommand = cloneCommand;
            this.requestorPatchCommand = requestorPatchCommand;

            _lineItemCreateCommand = lineItemCreateCommand;
            _lineItemUpdateCommand = lineItemUpdateCommand;
            _lineItemDeleteCommand = lineItemDeleteCommand;
        }

        #region CRUD Operations

        public async Task<Response<List<ProcurementDto>>> GetProcurementsAsync(ProcurementsCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<ProcurementListCriteria>(criteria);
                var procurements = await _listQuery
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

        public async Task<Response<ProcurementDto>> GetProcurementAsync(Guid id, bool downloadAttachment = true)
        {
            try
            {
                var procurement = await _listQuery
                    .GetQuery(new ProcurementListCriteria() { Id = id , IncludeDetails = true })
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
                var lineItem = await Task.Run(() => _lineItemQuery
                    .GetQuery(criteria).FirstOrDefault());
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
            catch(DatabaseAccessException dbError)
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
        public async Task<Response<AttachmentDto>> GetProcurementAttachmentAsync(Guid id, Guid attachmentId)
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

                var isExists = procurement.Attachments.Any(x => x.Id == attachmentId);
                if (!isExists)
                {
                    Logger.LogError($"Attachment with ID: {attachmentId} is not found on the procurement data with ID: {id}");
                    return Response<AttachmentDto>.NotFoundError(
                        $"Attachment with id {attachmentId} is not found.");
                }

                return await _attachmentService.GetAttachmentAsync(attachmentId);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error retreiving attachment, ProcurementId:{id}, AttachmentId:{attachmentId}");
                return Response<AttachmentDto>.BadRequestError(
                    $"Error while retrieving attachment with id: {attachmentId}.");
            }
        }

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
                    EntityType = EntityType.Procurement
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

        #region Private Methods
        public async Task SendNotification(ProcurementLineItemDto beforeChangeLineItem)
        {
            // Get Changes on Patch
            var patchChanges = await Task.Run(() => lineItemPatchChangesQuery
                .GetQuery(new ProcurementItemPatchChangesQueryFilter { BeforeChangeLineItemData = beforeChangeLineItem })
                .FirstOrDefault());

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
                            { "code", patchChanges.LineItem.Code },
                            { "description", patchChanges.LineItem.Description },
                            { "allocation", patchChanges.LineItem.AccountAllocation.ToString()},
                            { "quantity", patchChanges.LineItem.Quantity.ToString()},
                            { "unit_price", patchChanges.LineItem.UnitPrice.ToString("F")},
                            { "amount", patchChanges.LineItem.TotalAmount.ToString("F")},
                            { "status", patchChanges.LineItem.Status.ToString() },
                            { "processed_by", UserContext.FullName}
                        };

                    // [Portal] (PO/Reference) - Title/Brief Description (max 20 chars) or PO-Item
                    var emailSubject = new StringBuilder();
                    emailSubject.AppendFormat("[{0}] ({1}) - {2}",
                        ApiConstants.EmailSubjectPortal,
                        patchChanges.OrderNo,
                        patchChanges.LineItem.Code);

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
        #endregion

        #region Helpers
        private async Task GetRelatedAttachmentsAsync(ProcurementDto procurement)
        {
            if (Equals(procurement.Attachments, null)) {  return; }

            var attachmentResponse = await _attachmentService.GetAttachmentsAsync(
                new AttachmentsCriteriaDto
                {
                    EntityId = procurement.Id,
                    EntityType = EntityType.Procurement,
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
                    EntityType = EntityType.Procurement,
                    FileName = file.FileName,
                    SavedFileName = CommonUtility.AddTimeStamp(file.FileName),
                    Content = file.HasContent ?
                        Convert.FromBase64String(file.Base64Contents) : null
                });

            if(!saveAttachments.IsNullOrEmpty())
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

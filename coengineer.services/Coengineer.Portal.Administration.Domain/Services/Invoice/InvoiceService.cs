using System;
using System.Collections.Generic;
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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Administration.Domain
{
    public class InvoiceService(
        AdministrationDbContext context,
        IMapper mapper,
        ILogger<InvoiceService> logger,

        IFeatureOperation featureOperation,
        IApprovalService approvalService,
        IAttachmentService attachmentService,
        ISettingService settingService,
        IEmailService emailService,
        IUserService userService,

        IInvoiceListQuery invoicelistQuery,
        IInvoiceLineItemQuery lineItemQuery,
        IInvoiceSummaryQuery summaryQuery,
        IInvoiceStatusQuery statusQuery,
        IInvoiceThresholdQuery thresholdQuery,

        IInvoiceCreateCommand createCommand,
        IInvoiceUpdateCommand updateCommand,
        IInvoiceDeleteCommand deleteCommand,
        IInvoiceLineItemCreateCommand lineItemCreateCommand,
        IInvoiceLineItemUpdateCommand lineItemUpdateCommand,
        IInvoiceLineItemDeleteCommand lineItemDeleteCommand,
        IInvoiceStatusHistoryCreateCommand statusHistoryCreateCommand,
        IInvoiceSplitCreateCommand invoiceSplitCreateCommand)
                : EntityServiceBase<AdministrationDbContext>(context, context.UserContext, mapper, logger), IInvoiceService
    {
        private readonly IFeatureOperation featureOperation = featureOperation;
        private readonly IApprovalService _approvalService = approvalService;
        private readonly IAttachmentService _attachmentService = attachmentService;
        private readonly ISettingService settingService = settingService;
        private readonly IEmailService emailService = emailService;
        private readonly IUserService userService = userService;

        private readonly IInvoiceListQuery _invoicelistQuery = invoicelistQuery;
        private readonly IInvoiceLineItemQuery _lineItemQuery = lineItemQuery;
        private readonly IInvoiceSummaryQuery summaryQuery = summaryQuery;
        private readonly IInvoiceStatusQuery statusQuery = statusQuery;
        private readonly IInvoiceThresholdQuery thresholdQuery = thresholdQuery;

        private readonly IInvoiceCreateCommand _createCommand = createCommand;
        private readonly IInvoiceUpdateCommand _updateCommand = updateCommand;
        private readonly IInvoiceDeleteCommand _deleteCommand = deleteCommand;
        private readonly IInvoiceLineItemCreateCommand _lineItemCreateCommand = lineItemCreateCommand;
        private readonly IInvoiceLineItemUpdateCommand _lineItemUpdateCommand = lineItemUpdateCommand;
        private readonly IInvoiceLineItemDeleteCommand _lineItemDeleteCommand = lineItemDeleteCommand;
        private readonly IInvoiceStatusHistoryCreateCommand statusHistoryCreateCommand = statusHistoryCreateCommand;
        private readonly IInvoiceSplitCreateCommand invoiceSplitCreateCommand = invoiceSplitCreateCommand;

        public async Task<Response<List<InvoiceDto>>> GetInvoicesAsync(InvoicesCriteriaDto criteria)
        {
            try
            {
                var listingCriteria = Mapper.Map<InvoiceListCriteria>(criteria);
                var invoices = await _invoicelistQuery
                    .SetSorting(criteria.Sorting)
                    .GetQuery(listingCriteria)
                    .ToListAsync();
                var totalCount = _invoicelistQuery.GetTotalCount();

                return Response<List<InvoiceDto>>.Success(invoices, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<InvoiceDto>>.BadRequestError(
                    $"Error while retrieving invoices.");
            }
        }

        public async Task<Response<List<InvoiceDetailSummaryDto>>> GetInvoiceByIdsAsync(List<Guid> ids)
        {
            try
            {
                var invoiceList = await summaryQuery
                   .GetQuery(new InvoiceSummaryQueryFilter { Ids = ids })
                   .ToListAsync();

                return Response<List<InvoiceDetailSummaryDto>>.Success(invoiceList);
            }
            catch (Exception ex)
            {
                var message = $"Error occurred during obtainment of the invoice summary list for {UserContext.Email}.";
                Logger.LogError(ex, message);
                return Response<List<InvoiceDetailSummaryDto>>.BadRequestError(message);
            }
        }

        public async Task<Response<InvoiceDto>> GetInvoiceAsync(Guid id, bool downloadAttachment = true)
        {
            try
            {
                var invoice = await _invoicelistQuery
                    .GetQuery(new InvoiceListCriteria() { Id = id, IncludeDetails = true })
                    .FirstOrDefaultAsync();
                if (invoice == null)
                {
                    Logger.LogError("Invoice with ID: {id} is not found.", id);
                    return Response<InvoiceDto>.NotFoundError(
                        $"Invoice with id {id} is not found.");
                }

                await GetInvoiceStatusAsync(invoice);

                if (downloadAttachment)
                {
                    await GetRelatedAttachmentsAsync(invoice);
                }

                return Response<InvoiceDto>.Success(invoice);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<InvoiceDto>.BadRequestError(
                    $"Error while retrieving invoice with id {id}.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateInvoiceAsync(InvoiceCreateDto createPayload)
        {
            try
            {
                var validationErrors = ValidateProperties(createPayload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<InvoiceCreateCommandModel>(createPayload);
                await _createCommand.ExecuteAsync(commandModel);

                var entityResult = _createCommand.GetResult();

                // Dispatch Draft Approval History
                await _approvalService.DispatchApprovalActionAsync(
                    ApprovalActionRequestDto.CreateDraftRequest(
                        UserContext.UserId,
                        entityResult.Id,
                        commandModel.EntityId,
                        EntityType.Invoice));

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
                    $"Error while creating invoice.");
            }
        }


        public async Task<Response<IdResponseDto>> UpdateInvoiceAsync(Guid id,
            InvoiceUpdateDto updatePayload)
        {
            try
            {
                var validationErrors = ValidateProperties(updatePayload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<InvoiceUpdateCommandModel>(updatePayload);
                commandModel.InvoiceId = id;
                await _updateCommand.ExecuteAsync(commandModel);
                var entityResult = _updateCommand.GetResult();

                // Dispatch Draft Approval History
                await _approvalService.DispatchApprovalActionAsync(
                    ApprovalActionRequestDto.CreateDraftRequest(
                        UserContext.UserId,
                        entityResult.Id,
                        entityResult.EntityId,
                        EntityType.Invoice));

                // Upload Attachments
                await SaveRelatedAttachmentsAsync(entityResult, updatePayload.Attachments);

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating invoice with id {id}.");
            }
        }

        public async Task<Response<IdResponseDto>> PatchInvoiceAsync(Guid id, InvoicePatchDto patch)
        {
            try
            {
                var validationErrors = ValidateProperties(patch);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var patchResponse = await ApplyPatchAsync<Invoice>(id, patch);

                if (patch.Status.HasValue)
                {
                    // Update Invoice Status
                    await statusHistoryCreateCommand.ExecuteAsync(new()
                    {
                        InvoiceId = id,
                        Status = patch.Status.Value,
                        Type = CreationType.Manual
                    });
                }

                return patchResponse;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while patching invoice with id: {id}.");
            }
        }

        public async Task<Response<IdResponseDto>> RaiseInvoiceAsync(Guid id)
        {
            try
            {
                var invoice = await statusQuery
                    .GetQuery(new InvoiceStatusQueryCriteria { Id = id })
                    .FirstOrDefaultAsync();
                if (invoice == null)
                {
                    Logger.LogError("Invoice with ID: {id} is not found.", id);
                    return Response<IdResponseDto>.NotFoundError(
                        $"Invoice with id {id} is not found.");
                }

                // Update status to Invoice Raised
                if (invoice.StatusHistories.IsNullOrEmpty() ||
                    invoice.StatusHistories.OrderByDescending(i => i.CreatedOn)
                        .FirstOrDefault().Status != InvoiceStatus.InvoiceRaised)
                {
                    await statusHistoryCreateCommand.ExecuteAsync(new()
                    {
                        InvoiceId = id,
                        Status = InvoiceStatus.InvoiceRaised,
                        Remarks = "Invoice have been submitted for approval.",
                        Type = CreationType.Automatic
                    });
                }

                // Dispatch Submit Approval History
                await _approvalService.DispatchApprovalActionByUserAsync(
                    new ApprovalActionRequestDto
                    {
                        Action = ApprovalAction.Submit,
                        EntityId = id,
                        EntityReferenceId = invoice.EntityId,
                        EntityType = EntityType.Invoice,
                        EntityUserId = UserContext.UserId,
                    });

                var companySettingResponse = await settingService.GetCompanySettingAsync();
                if (companySettingResponse.Succeeded)
                {
                    var settingCompany = companySettingResponse.Data;
                    if (settingCompany != null && !settingCompany.Value.InvoiceUserIds.IsNullOrEmpty())
                    {
                        await SendNotification(invoice, settingCompany.Value.InvoiceUserIds);
                    }
                }

                return Response<IdResponseDto>.Success(new IdResponseDto { Id = invoice.Id });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while raising invoice with id: {id}.");
            }
        }

        /// <inheritdoc/>
        public async Task<Response<IdResponseDto>> DeleteInvoiceAsync(Guid id)
        {
            try
            {
                var commandModel = new InvoiceDeleteCommandModel() { InvoiceId = id };
                await _deleteCommand.ExecuteAsync(commandModel);
                var result = _deleteCommand.GetResult();

                return Response<IdResponseDto>.Success(result);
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
                    $"Error while deleting invoice with id: {id}.");
            }
        }

        public async Task<Response<List<InvoiceLineItemDto>>> GetInvoiceLineItemsAsync(Guid invoiceId)
        {
            try
            {
                var invoiceLineItems = await _lineItemQuery
                    .GetQuery(new InvoiceItemListCriteria() { InvoiceId = invoiceId })
                    .ToListAsync();
                var totalCount = _lineItemQuery.GetTotalCount();

                return Response<List<InvoiceLineItemDto>>.Success(invoiceLineItems, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<InvoiceLineItemDto>>.BadRequestError(
                    $"Error while retrieving invoice line items.");
            }
        }

        public async Task<Response<InvoiceLineItemDto>> GetInvoiceLineItemAsync(
            Guid invoiceId,
            Guid lineItemId)
        {
            try
            {
                var criteria = new InvoiceItemListCriteria { Id = lineItemId, InvoiceId = invoiceId };
                var invoiceLineItem = await _lineItemQuery
                    .GetQuery(criteria).FirstOrDefaultAsync();

                return Response<InvoiceLineItemDto>.Success(invoiceLineItem);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<InvoiceLineItemDto>.BadRequestError(
                    $"Error while updating invoice line item with id: {lineItemId}.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateInvoiceLineItemAsync(
            Guid invoiceId,
            InvoiceLineItemSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<InvoiceLineItemCreateCommandModel>(payload);
                commandModel.InvoiceId = invoiceId;

                await _lineItemCreateCommand.ExecuteAsync(commandModel);

                var entityResult = _lineItemCreateCommand.GetResult();
                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating invoice line item.");
            }
        }

        public async Task<Response<IdResponseDto>> UpdateInvoiceLineItemAsync(
            Guid invoiceId,
            Guid lineItemId,
            InvoiceLineItemSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<InvoiceLineItemUpdateCommandModel>(payload);
                commandModel.InvoiceId = invoiceId;
                commandModel.InvoiceLineItemId = lineItemId;

                await _lineItemUpdateCommand.ExecuteAsync(commandModel);

                var entityResult = _lineItemUpdateCommand.GetResult();
                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating invoice line item with id {lineItemId}.");
            }
        }

        public async Task<Response<IdResponseDto>> PatchInvoiceLineItemAsync(
            Guid invoiceId,
            Guid lineItemId,
            InvoiceLineItemPatchDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                return await ApplyPatchAsync<InvoiceLineItem>(lineItemId, payload);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating invoice line item with id: {lineItemId}");
            }
        }

        public async Task<Response<bool>> DeleteInvoiceLineItemAsync(Guid id)
        {
            try
            {
                var commandModel = new InvoiceLineItemDeleteCommandModel() { InvoiceLineItemId = id };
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
                    $"Error while deleting invoice line item with id: {id}.");
            }
        }

        #region Invoice Attachments Download
        public async Task<Response<AttachmentDto>> GetInvoiceAttachmentsByZipAsync(Guid id)
        {
            try
            {
                var invoice = await _invoicelistQuery
                   .GetQuery(new InvoiceListCriteria() { Id = id })
                   .FirstOrDefaultAsync();
                if (invoice == null)
                {
                    Logger.LogError($"Invoice with ID: {id} is not found.");
                    return Response<AttachmentDto>.NotFoundError(
                        $"Invoice with id {id} is not found.");
                }

                return await _attachmentService.DownloadAttachmentsAsync(new DownloadZipAttachmentsCriteriaDto
                {
                    FileName = invoice.OrderReference,
                    EntityId = invoice.Id,
                    EntityType = AttachmentEntityType.Invoice
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error downloading attachments, InvoiceId:{id}");
                return Response<AttachmentDto>.BadRequestError(
                    $"Error downloading attachments with id: {id}.");
            }
        }

        public async Task<Response<InvoiceDetailSummaryDto>> GetInvoiceDetailSummaryAsync(Guid id)
        {
            try
            {
                var detailSummary = await summaryQuery
                   .GetQuery(new InvoiceSummaryQueryFilter { InvoiceId = id })
                   .FirstOrDefaultAsync();
                if (detailSummary == null)
                {
                    Logger.LogError($"Invoice with ID: {id} is not found.");
                    return Response<InvoiceDetailSummaryDto>.NotFoundError(
                        $"Invoice with id {id} is not found.");
                }

                return Response<InvoiceDetailSummaryDto>.Success(detailSummary);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error on obtaining invoice summary, InvoiceId:{id}");
                return Response<InvoiceDetailSummaryDto>.BadRequestError(
                    $"Error on obtaining invoice summary with id: {id}.");
            }
        }

        public async Task<Response<EntityThresholdDto>> CheckInvoiceThresholdAsync(Guid id)
        {
            try
            {
                var invoiceThresholdInfo = await thresholdQuery
                   .GetQuery(new() { InvoiceId = id })
                   .FirstOrDefaultAsync();
                if (invoiceThresholdInfo == null)
                {
                    Logger.LogError($"Invoice with ID: {id} is not found.");
                    return Response<EntityThresholdDto>.NotFoundError(
                        $"Invoice with id {id} is not found.");
                }

                return Response<EntityThresholdDto>.Success(invoiceThresholdInfo);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error on obtaining invoice threshold, InvoiceId:{id}");
                return Response<EntityThresholdDto>.BadRequestError(
                    $"Error on obtaining invoice threshold with id: {id}.");
            }
        }

        /// <inheritdoc/>
        public async Task<Response<IdResponseDto>> SplitInvoiceAsync(Guid id, InvoiceSplitSaveDto payload)
        {
            try
            {
                var createModel = Mapper.Map<InvoiceSplitCreateCommandModel>(payload);
                createModel.InvoiceId = id;

                await invoiceSplitCreateCommand.ExecuteAsync(createModel);
                var result = invoiceSplitCreateCommand.GetResult();

                // Dispatch Draft Approval History
                await _approvalService.DispatchApprovalActionAsync(
                    ApprovalActionRequestDto.CreateDraftRequest(
                        UserContext.UserId,
                        result.Id,
                        result.EntityId,
                        EntityType.Invoice));

                return Response<IdResponseDto>.Success(new IdResponseDto { Id = result.Id });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error on splitting invoice, InvoiceId:{id}");
                return Response<IdResponseDto>.BadRequestError(
                    $"Error on obtaining invoice threshold with id: {id}.");
            }
        }
        #endregion

        #region Private Methods
        private async Task SendNotification(Invoice invoice, IEnumerable<Guid> invoiceUserIds)
        {
            // If status is changed
            var featureFlags = await featureOperation.GetEnabledFeaturesAsync(UserContext.Email);
            if (featureFlags.Any(flag => flag == "enable_invoice_raised_notification"))
            {

                var usersResponse = await userService.GetUsersAsync(new UsersCriteriaDto
                {
                    Ids = invoiceUserIds.ToList()
                });
                if (!usersResponse.Succeeded)
                {
                    Logger.LogError("Error while retrieving users for invoice notification.");
                    return;
                }

                var contentList = new Dictionary<string, string>
                {
                    { "order_reference", invoice.OrderReference},
                    { "description", invoice.Title},
                    { "invoice_number", invoice.InvoiceNo },
                    { "client", invoice.Vendor != null ? invoice.Vendor.Name : invoice.InvoiceTo },
                    { "invoice_date", invoice.InvoiceDate.Value.ToString(ApiConstants.DefaultDateFormat) },
                    { "payment_date", invoice.PaymentDate.Value.ToString(ApiConstants.DefaultDateFormat) },
                    { "amount", invoice.LineItems.Sum(item => item.UnitPrice * item.Quantity).ToString("F")},
                    { "processed_by", UserContext.FullName},
                };

                // [Portal] (Order Reference) - Title
                var emailSubject = new StringBuilder();
                emailSubject.AppendFormat("[{0}] ({1}) - {2}",
                    ApiConstants.EmailSubjectPortal,
                    invoice.OrderReference,
                    invoice.Title);

                var updateStatus = new EmailMessage(
                    EmailType.InvoiceRaised,
                    usersResponse.Data.Select(u => u.Email).ToList(),
                    emailSubject.ToString(),
                    contentList, null);

                // Send Notification Update to subscribe users
                await emailService.SendEmailAsync(updateStatus);
            }
        }
        #endregion

        #region Helpers

        private async Task GetInvoiceStatusAsync(InvoiceDto invoiceDto)
        {
            var approvalStatusResponse = await _approvalService.GetApprovalStatusAsync(
                new ApprovalStatusRequestDto()
                {
                    EntityId = invoiceDto.Id,
                    EntityType = EntityType.Invoice
                });

            invoiceDto.ApprovalStatus = approvalStatusResponse.Data?.Status ?? ApprovalStatus.None;
            invoiceDto.ApprovalProcessor = approvalStatusResponse.Data?.ApprovalProcessor;
        }

        private async Task GetRelatedAttachmentsAsync(InvoiceDto invoice)
        {
            if (Equals(invoice.Attachments, null)) { return; }

            var attachmentResponse = await _attachmentService.GetAttachmentsAsync(
                new AttachmentsCriteriaDto
                {
                    EntityId = invoice.Id,
                    EntityType = AttachmentEntityType.Invoice,
                });

            invoice.Attachments = attachmentResponse.Data;
        }

        private async Task UploadRelatedAttachmentsAsync(
            Invoice invoice,
            IEnumerable<AttachmentRequestDto> attachments)
        {
            if (attachments.IsNullOrEmpty())
                return;

            var saveAttachments = attachments
                .Where(entity => !entity.IsExisting)
                .Select(file => new AttachmentUploadDto()
                {
                    EntityId = invoice.Id,
                    EntityType = AttachmentEntityType.Invoice,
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
            Invoice invoice,
            IEnumerable<AttachmentRequestDto> attachments)
        {
            // Determine removed attachments
            var allAttachments = invoice.Attachments;
            var removeAttachments = allAttachments?.Where(source => !attachments.IsNullOrEmpty() ?
                !attachments.Any(attachment => attachment.Id.HasValue ?
                        attachment.Id.Value.Equals(source.Id) : false) : true)
                .ToList();

            // Remove the attachments
            if (!removeAttachments.IsNullOrEmpty())
                foreach (var record in removeAttachments)
                    await _attachmentService.DeleteAttachmentAsync(record.Id);

            await UploadRelatedAttachmentsAsync(invoice, attachments);
        }

        #endregion
    }
}

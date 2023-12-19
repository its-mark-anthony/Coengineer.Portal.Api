using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public class InvoiceService
        : EntityServiceBase<AdministrationDbContext>, IInvoiceService
    {
        private readonly IApprovalService _approvalService;
        private readonly IAttachmentService _attachmentService;

        private readonly IInvoiceListQuery _invoicelistQuery;
        private readonly IInvoiceLineItemQuery _lineItemQuery;

        private readonly IInvoiceCreateCommand _createCommand;
        private readonly IInvoiceUpdateCommand _updateCommand;
        private readonly IInvoiceDeleteCommand _deleteCommand;
        private readonly IInvoiceLineItemCreateCommand _lineItemCreateCommand;
        private readonly IInvoiceLineItemUpdateCommand _lineItemUpdateCommand;
        private readonly IInvoiceLineItemDeleteCommand _lineItemDeleteCommand;

        public InvoiceService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<InvoiceService> logger,

            IApprovalService approvalService,
            IAttachmentService attachmentService,

            IInvoiceListQuery invoicelistQuery,
            IInvoiceLineItemQuery lineItemQuery,

            IInvoiceCreateCommand createCommand,
            IInvoiceUpdateCommand updateCommand,
            IInvoiceDeleteCommand deleteCommand,
            IInvoiceLineItemCreateCommand lineItemCreateCommand,
            IInvoiceLineItemUpdateCommand lineItemUpdateCommand,
            IInvoiceLineItemDeleteCommand lineItemDeleteCommand)
            : base(context, context.UserContext, mapper, logger)
        {
            _approvalService = approvalService;
            _attachmentService = attachmentService;

            _invoicelistQuery = invoicelistQuery;
            _lineItemQuery = lineItemQuery;

            _createCommand = createCommand;
            _updateCommand = updateCommand;
            _deleteCommand = deleteCommand;
            _lineItemCreateCommand = lineItemCreateCommand;
            _lineItemUpdateCommand = lineItemUpdateCommand;
            _lineItemDeleteCommand = lineItemDeleteCommand;
        }

        public async Task<Response<List<InvoiceDto>>> GetInvoicesAsync(
            InvoicesCriteriaDto criteria)
        {
            try
            {
                var listingCriteria = Mapper.Map<InvoiceListCriteria>(criteria);
                var invoices = await _invoicelistQuery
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

        public async Task<Response<InvoiceDto>> GetInvoiceAsync(Guid id)
        {
            try
            {
                var invoice = await _invoicelistQuery
                    .GetQuery(new InvoiceListCriteria() { Id = id, IncludeDetails = true})
                    .FirstOrDefaultAsync();
                if (invoice == null)
                {
                    Logger.LogError("Invoice with ID: {id} is not found.", id);
                    return Response<InvoiceDto>.NotFoundError(
                        $"Invoice with id {id} is not found.");
                }

                await GetInvoiceStatusAsync(invoice);

                await GetRelatedAttachmentsAsync(invoice);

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

                return await ApplyPatchAsync<Invoice>(id, patch);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while patching invoice with id: {id}.");
            }
        }

        public async Task<Response<bool>> DeleteInvoiceAsync(Guid id)
        {
            try
            {
                var commandModel = new InvoiceDeleteCommandModel() { InvoiceId = id };
                await _deleteCommand.ExecuteAsync(commandModel);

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
                var invoiceLineItem = await Task.Run(() => _lineItemQuery
                    .GetQuery(criteria).FirstOrDefault());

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
        public async Task<Response<AttachmentDto>> GetInvoiceAttachmentAsync(Guid id, Guid attachmentId)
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

                var isExists = invoice.Attachments.Any(x => x.Id == attachmentId);
                if (!isExists)
                {
                    Logger.LogError($"Attachment with ID: {attachmentId} is not found on the invoice data with ID: {id}");
                    return Response<AttachmentDto>.NotFoundError(
                        $"Attachment with id {attachmentId} is not found.");
                }

                return await _attachmentService.GetAttachmentAsync(attachmentId);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error retreiving attachment, InvoiceId:{id}, AttachmentId:{attachmentId}");
                return Response<AttachmentDto>.BadRequestError(
                    $"Error while retrieving attachment with id: {attachmentId}.");
            }
        }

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
                    EntityType = EntityType.Invoice
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error downloading attachments, InvoiceID:{id}");
                return Response<AttachmentDto>.BadRequestError(
                    $"Error downloading attachments with id: {id}.");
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
            if (Equals(invoice.Attachments, null)) {  return; }

            var attachmentResponse = await _attachmentService.GetAttachmentsAsync(
                new AttachmentsCriteriaDto
                {
                    EntityId = invoice.Id,
                    EntityType = EntityType.Invoice,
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
                    EntityType = EntityType.Invoice,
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

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Shared;
using Coengineer.Portal.EventBus;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.Domain
{
    public class ProcurementService
        : EntityServiceBase<AdministrationDbContext>, IProcurementService
    {
        private readonly IEventBus _eventBus;
        private readonly IApprovalService _approvalService;
        private readonly ICompanyService _companyService;
        private readonly IAttachmentService _attachmentService;

        private readonly IProcurementListingQuery _listingQuery;
        private readonly IProcurementQuery _procurementQuery;
        private readonly IProcurementItemQuery _lineItemQuery;

        private readonly IProcurementCreateCommand _createCommand;
        private readonly IProcurementUpdateCommand _updateCommand;
        private readonly IProcurementCloneCommand _cloneCommand;

        private readonly IProcurementItemCreateCommand _lineItemCreateCommand;
        private readonly IProcurementItemUpdateCommand _lineItemUpdateCommand;
        private readonly IProcurementItemDeleteCommand _lineItemDeleteCommand;

        public ProcurementService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<ProcurementService> logger,

            IEventBus eventBus,
            IApprovalService approvalService,
            ICompanyService companyService,
            IAttachmentService attachmentService,

            IProcurementListingQuery listingQuery,
            IProcurementQuery procurementQuery,
            IProcurementItemQuery lineItemQuery,

            IProcurementCreateCommand createCommand,
            IProcurementUpdateCommand updateCommand,
            IProcurementCloneCommand cloneCommand,
            IProcurementItemCreateCommand lineItemCreateCommand,
            IProcurementItemUpdateCommand lineItemUpdateCommand,
            IProcurementItemDeleteCommand lineItemDeleteCommand)
            : base(context, context.UserContext, mapper, logger)
        {
            _approvalService = approvalService;
            _companyService = companyService;
            _attachmentService = attachmentService;
            _eventBus = eventBus;

            _listingQuery = listingQuery;
            _procurementQuery = procurementQuery;
            _lineItemQuery = lineItemQuery;

            _createCommand = createCommand;
            _updateCommand = updateCommand;
            _cloneCommand = cloneCommand;

            _lineItemCreateCommand = lineItemCreateCommand;
            _lineItemUpdateCommand = lineItemUpdateCommand;
            _lineItemDeleteCommand = lineItemDeleteCommand;
        }

        public async Task<Response<List<ProcurementSummaryDto>>> GetProcurementsAsync(ProcurementsCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<ProcurementListingCriteria>(criteria);
                var procurements = await Task.Run(() => _listingQuery
                    .GetQuery(listCriteria).ToList());

                return Response<List<ProcurementSummaryDto>>.Success(procurements);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ProcurementSummaryDto>>.BadRequestError(
                    $"Error while retrieving procurements.");
            }
        }

        public async Task<Response<ProcurementDto>> GetProcurementAsync(Guid id)
        {
            try
            {
                var procurement = await _procurementQuery
                    .GetQuery(new BaseCriteria() { Id = id })
                    .ToListAsync();

                var mappedEntity = procurement.FirstOrDefault();
                await GetProcurementStatusAsync(mappedEntity);
                await GetRelatedAttachmentsAsync(mappedEntity);

                return Response<ProcurementDto>.Success(mappedEntity);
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

                // Dispatch the creation of approval history
                var eventPayload = new ExecuteApprovalActionEvent()
                {
                    ExecutorUserId = UserContext.UserId,
                    Requests = new List<ApprovalActionRequestDto>()
                {
                    ApprovalActionRequestDto.CreateDraftRequest(
                        UserContext.UserId,
                        entityResult.Id,
                        entityResult.EntityId,
                        EntityType.Procurement)
                }
                };
                _eventBus.Publish(eventPayload);

                // Upload Attachments
                await UploadRelatedAttachmentsAsync(entityResult, createPayload.Vendor);

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch(Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating project budget.");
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

                // Dispatch the creation of approval history
                var eventPayload = new ExecuteApprovalActionEvent()
                {
                    ExecutorUserId = UserContext.UserId,
                    Requests = new List<ApprovalActionRequestDto>()
                {
                    ApprovalActionRequestDto.CreateDraftRequest(
                        UserContext.UserId,
                        entityResult.Id,
                        entityResult.EntityId,
                        EntityType.Procurement)
                }
                };
                _eventBus.Publish(eventPayload);

                // Upload Attachments
                await SaveRelatedAttachmentsAsync(entityResult, updatePayload.Vendor);

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating procurement with id: {id}.");
            }
        }

        public async Task<Response<IdResponseDto>> CloneProcurementAsync(Guid id)
        {
            try
            {
                var commandModel = new ProcurementCloneCommandModel() { Id = id };
                await _cloneCommand.ExecuteAsync(commandModel);

                var entityResult = _cloneCommand.GetResult();

                // Dispatch the creation of approval history
                var eventPayload = new ExecuteApprovalActionEvent()
                {
                    ExecutorUserId = UserContext.UserId,
                    Requests = new List<ApprovalActionRequestDto>()
                {
                    ApprovalActionRequestDto.CreateDraftRequest(
                        UserContext.UserId,
                        entityResult.Id,
                        entityResult.EntityId,
                        EntityType.Procurement)
                }
                };
                _eventBus.Publish(eventPayload);

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while cloning procurement with id: {id}.");
            }
        }

        public async Task<Response<List<ProcurementItemDto>>> GetProcurementItemsAsync(Guid procurementId)
        {
            try
            {
                var criteria = new ProcurementItemListCriteria { ProcurementId = procurementId };
                var procurements = await Task.Run(() => _lineItemQuery
                    .GetQuery(criteria).ToList());

                return Response<List<ProcurementItemDto>>.Success(procurements);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ProcurementItemDto>>.BadRequestError(
                    $"Error while retrieving procurement line items.");
            }
        }

        public async Task<Response<ProcurementItemDto>> GetProcurementItemAsync(Guid procurementId, Guid itemId)
        {
            try
            {
                var criteria = new ProcurementItemListCriteria { Id = itemId, ProcurementId = procurementId };
                var procurement = await Task.Run(() => _lineItemQuery
                    .GetQuery(criteria).FirstOrDefault());

                return Response<ProcurementItemDto>.Success(procurement);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<ProcurementItemDto>.BadRequestError(
                    $"Error while updating procurement line item with id: {itemId}.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateProcurementItemAsync(
            Guid procurementId,
            ProcurementItemSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<ProcurementItemCreateCommandModel>(payload);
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

        public async Task<Response<IdResponseDto>> UpdateProcurementItemAsync(
            Guid procurementId,
            Guid itemId,
            ProcurementItemSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<ProcurementItemUpdateCommandModel>(payload);
                commandModel.ProcurementItemId = itemId;

                await _lineItemUpdateCommand.ExecuteAsync(commandModel);

                var entityResult = _lineItemUpdateCommand.GetResult();
                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating procurement line item with id: {itemId}");
            }
        }

        public async Task<Response<bool>> DeleteProcurementItemAsync(Guid id)
        {
            try
            {
                var commandModel = new ProcurementItemDeleteCommandModel() { ProcurementItemId = id };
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

        private async Task GetProcurementStatusAsync(ProcurementDto procurement)
        {
            var approvalStatusResponse = await _approvalService.GetApprovalStatusAsync(
                new ApprovalStatusRequestDto()
                {
                    EntityId = procurement.Id,
                    EntityType = EntityType.Procurement,
                    EntityParentId = procurement.EntityId,
                });

            procurement.ApprovalStatus = approvalStatusResponse.Data?.Status ?? ApprovalStatus.None;
            procurement.ApprovalProcessor = approvalStatusResponse.Data?.ApprovalProcessor;
        }

        private async Task GetRelatedAttachmentsAsync(ProcurementDto procurement)
        {
            if (Equals(procurement.Vendor, null))
                return;

            var attachmentResponse = await _attachmentService.GetAttachmentsAsync(
                new Request<AttachmentsCriteria>(
                    new AttachmentsCriteria()
                    {
                        EntityId = procurement.Vendor.Id,
                        EntityType = EntityType.Procurement,
                    })
                );

            procurement.Vendor.Attachments = attachmentResponse.Data;
        }

        private async Task UploadRelatedAttachmentsAsync(
            Procurement procurement,
            VendorSaveDto vendor)
        {
            if (Equals(vendor, null) ||
                vendor.Attachments.IsNullOrEmpty())
                return;

            var saveAttachments = vendor.Attachments
                .Where(entity => !entity.IsExisting)
                .Select(file => new AttachmentUploadDto()
                {
                    EntityId = procurement.Vendor.Id,
                    EntityType = EntityType.Procurement,
                    FileName = file.FileName,
                    SavedFileName = CommonUtility.AddTimeStamp(file.FileName),
                    Content = file.HasContent ?
                        Convert.FromBase64String(file.Base64Contents) : null
                });

            var attachmentResponse = await _attachmentService.UploadAttachmentsAsync(
                new AttachmentUploadRequestsDto()
                {
                    Attachments = saveAttachments
                });
        }

        private async Task SaveRelatedAttachmentsAsync(
            Procurement procurement,
            VendorSaveDto vendor)
        {
            // Determine removed attachments
            var attachmentList = vendor?.Attachments;
            var allAttachments = procurement.Vendor?.Attachments;
            var removeAttachments = allAttachments?.Where(source => !Equals(attachmentList, null)?
                !attachmentList.Any(attachment => attachment.Id.HasValue ?
                        attachment.Id.Value.Equals(source.Id) : false) : true)
                .ToList();

            // Remove the attachments
            if (!removeAttachments.IsNullOrEmpty())
                foreach (var record in removeAttachments)
                    await _attachmentService.DeleteAttachmentAsync(record.Id);

            await UploadRelatedAttachmentsAsync(procurement, vendor);
        }
    }
}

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
using Microsoft.Extensions.Logging;
using System.Diagnostics.Contracts;

namespace Coengineer.Portal.Administration.Domain
{
    public class ClientEngagementService
        : EntityServiceBase<AdministrationDbContext>, IClientEngagementService
    {
        private readonly IAttachmentService _attachmentService;

        private readonly IProjectClientContractListQuery _contractListQuery;
        private readonly IProjectClientPurchaseOrderListQuery _purchaseOrderListQuery;

        private readonly IProjectClientContractCreateCommand _createContractCommand;
        private readonly IProjectClientContractUpdateCommand _updateContractCommand;
        private readonly IProjectClientContractDeleteCommand _deleteContractCommand;

        private readonly IProjectClientPurchaseOrderCreateCommand _createPurchaseOrderCommand;
        private readonly IProjectClientPurchaseOrderUpdateCommand _updatePurchaseOrderCommand;
        private readonly IProjectClientPurchaseOrderDeleteCommand _deletePurchaseOrderCommand;

        public ClientEngagementService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<ClientEngagementService> logger,
            IAttachmentService attachmentService,

            IProjectClientContractListQuery contractListQuery,
            IProjectClientPurchaseOrderListQuery purchaseOrderListQuery,

            IProjectClientContractCreateCommand createContractCommand,
            IProjectClientContractUpdateCommand updateContractCommand,
            IProjectClientContractDeleteCommand deleteContractCommand,

            IProjectClientPurchaseOrderCreateCommand createPurchaseOrderCommand,
            IProjectClientPurchaseOrderUpdateCommand updatePurchaseOrderCommand,
            IProjectClientPurchaseOrderDeleteCommand deletePurchaseOrderCommand)
            : base(context, context.UserContext, mapper, logger)
        {
            _attachmentService = attachmentService;

            _contractListQuery = contractListQuery;
            _purchaseOrderListQuery = purchaseOrderListQuery;

            _createContractCommand = createContractCommand;
            _updateContractCommand = updateContractCommand;
            _deleteContractCommand = deleteContractCommand;

            _createPurchaseOrderCommand = createPurchaseOrderCommand;
            _updatePurchaseOrderCommand = updatePurchaseOrderCommand;
            _deletePurchaseOrderCommand = deletePurchaseOrderCommand;
        }

        public async Task<Response<List<ProjectClientPurchaseOrderDto>>> GetClientPurchaseOrderAsync(
            ProjectClientPurchaseOrderCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<ProjectClientPurchaseOrderListCriteria>(criteria);
                var purchaseOrders = await Task.Run(() => _purchaseOrderListQuery
                    .GetQuery(listCriteria).ToList());

                foreach (var record in purchaseOrders)
                    record.Attachments = await GetRelatedAttachmentsAsync(record.Id);

                var totalCount = _purchaseOrderListQuery.GetTotalCount();
                return Response<List<ProjectClientPurchaseOrderDto>>.Success(purchaseOrders, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ProjectClientPurchaseOrderDto>>.BadRequestError(
                    $"Error while retrieving project client engagement purchase orders.");
            }
        }

        public async Task<Response<ProjectClientPurchaseOrderDto>> GetClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId)
        {
            try
            {
                var purchaseOrders = await Task.Run(() => _purchaseOrderListQuery
                    .GetQuery(new ProjectClientPurchaseOrderListCriteria() { ProjectId = id, Id = purchaseOrderId })
                    .ToList());

                var mappedEntity = purchaseOrders.FirstOrDefault();
                mappedEntity.Attachments = await GetRelatedAttachmentsAsync(mappedEntity.Id);

                return Response<ProjectClientPurchaseOrderDto>.Success(mappedEntity);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<ProjectClientPurchaseOrderDto>.BadRequestError(
                    $"Error while retrieving project client purchase order with id: {purchaseOrderId}.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateClientPurchaseOrderAsync(
            Guid id,
            ProjectClientPurchaseOrderCreateDto createPayload)
        {
            try
            {
                var validationErrors = ValidateProperties(createPayload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<ProjectClientPurchaseOrderCreateCommandModel>(createPayload);
                commandModel.ProjectId = id;
                await _createPurchaseOrderCommand.ExecuteAsync(commandModel);

                var entityResult = _createPurchaseOrderCommand.GetResult();

                // Upload Attachments
                await UploadRelatedAttachmentsAsync(entityResult.Id, createPayload.Attachments);

                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating project client purchase order.");
            }
        }

        public async Task<Response<IdResponseDto>> UpdateClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId,
            ProjectClientPurchaseOrderUpdateDto updatePayload)
        {
            try
            {
                var validationErrors = ValidateProperties(updatePayload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<ProjectClientPurchaseOrderUpdateCommandModel>(updatePayload);
                commandModel.PurchaseOrderId = purchaseOrderId;
                await _updatePurchaseOrderCommand.ExecuteAsync(commandModel);

                var entityResult = _updatePurchaseOrderCommand.GetResult();

                // Upload Attachments
                await SaveRelatedAttachmentsAsync(entityResult.Id, entityResult.Attachments, updatePayload.Attachments);

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating project client purchase order with id: {purchaseOrderId}.");
            }
        }

        public async Task<Response<bool>> DeleteClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId)
        {

            try
            {
                var attachments = await GetRelatedAttachmentsAsync(purchaseOrderId);
                foreach (var attachment in attachments)
                    await _attachmentService.DeleteAttachmentAsync(attachment.Id);

                var commandModel = new ProjectClientPurchaseOrderDeleteCommandModel() {
                    PurchaseOrderId = purchaseOrderId };
                await _deletePurchaseOrderCommand.ExecuteAsync(commandModel);
                var entityResult = _deletePurchaseOrderCommand.GetResult();

                return Response<bool>.Success(true);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<bool>.BadRequestError(
                    $"Error while deleting project client engagement purchase order with id: {id}.");
            }
        }

        public async Task<Response<List<ProjectClientContractDto>>> GetClientContractAsync(
            ProjectClientContractCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<ProjectClientContractListCriteria>(criteria);
                var contracts = await Task.Run(() => _contractListQuery
                    .GetQuery(listCriteria).ToList());

                foreach (var record in contracts)
                    record.Attachments = await GetRelatedAttachmentsAsync(record.Id);

                var totalCount = _contractListQuery.GetTotalCount();
                return Response<List<ProjectClientContractDto>>.Success(contracts, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ProjectClientContractDto>>.BadRequestError(
                    $"Error while retrieving project client engagement contracts.");
            }
        }

        public async Task<Response<ProjectClientContractDto>> GetClientContractAsync(
            Guid id,
            Guid contractId)
        {
            try
            {
                var contracts = await Task.Run(() => _contractListQuery
                    .GetQuery(new ProjectClientContractListCriteria() { ProjectId = id, Id = contractId })
                    .ToList());

                var mappedEntity = contracts.FirstOrDefault();
                mappedEntity.Attachments = await GetRelatedAttachmentsAsync(mappedEntity.Id);

                return Response<ProjectClientContractDto>.Success(mappedEntity);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<ProjectClientContractDto>.BadRequestError(
                    $"Error while retrieving project client contract with id: {contractId}.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateClientContractAsync(
            Guid id,
            ProjectClientContractCreateDto createPayload)
        {

            try
            {
                var validationErrors = ValidateProperties(createPayload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<ProjectClientContractCreateCommandModel>(createPayload);
                commandModel.ProjectId = id;
                await _createContractCommand.ExecuteAsync(commandModel);

                var entityResult = _createContractCommand.GetResult();

                // Upload Attachments
                await UploadRelatedAttachmentsAsync(entityResult.Id, createPayload.Attachments);

                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating project client purchase order.");
            }
        }

        public async Task<Response<IdResponseDto>> UpdateClientContractAsync(
            Guid id,
            Guid contractId,
            ProjectClientContractUpdateDto updatePayload)
        {

            try
            {
                var validationErrors = ValidateProperties(updatePayload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<ProjectClientContractUpdateCommandModel>(updatePayload);
                commandModel.ContractId = contractId;
                await _updateContractCommand.ExecuteAsync(commandModel);

                var entityResult = _updateContractCommand.GetResult();

                // Upload Attachments
                await SaveRelatedAttachmentsAsync(entityResult.Id, entityResult.Attachments, updatePayload.Attachments);

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating project client contract with id: {contractId}.");
            }
        }

        public async Task<Response<bool>> DeleteClientContractAsync(
            Guid id,
            Guid contractId)
        {

            try
            {
                var attachments = await GetRelatedAttachmentsAsync(contractId);
                foreach (var attachment in attachments)
                    await _attachmentService.DeleteAttachmentAsync(attachment.Id);

                var commandModel = new ProjectClientContractDeleteCommandModel()
                {
                    ContractId = contractId
                };
                await _deleteContractCommand.ExecuteAsync(commandModel);
                var entityResult = _deleteContractCommand.GetResult();

                return Response<bool>.Success(true);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<bool>.BadRequestError(
                    $"Error while deleting project client engagement contract with id: {id}.");
            }
        }

        private async Task<ICollection<AttachmentDto>> GetRelatedAttachmentsAsync(Guid id)
        {
            var attachmentResponse = await _attachmentService.GetAttachmentsAsync(
                new AttachmentsCriteriaDto
                {
                    EntityId = id,
                    EntityType = EntityType.Project,
                });

            return attachmentResponse.Data;
        }

        private async Task UploadRelatedAttachmentsAsync(
            Guid id,
            IEnumerable<AttachmentRequestDto> attachments)
        {
            if (attachments.IsNullOrEmpty())
                return;

            var saveAttachments = attachments
                .Where(entity => !entity.IsExisting)
                .Select(file => new AttachmentUploadDto()
                {
                    EntityId = id,
                    EntityType = EntityType.Project,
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
            Guid id,
            ICollection<Attachment> existingAttachments,
            IEnumerable<AttachmentRequestDto> attachments)
        {
            // Determine removed attachments
            var removeAttachments = existingAttachments?.Where(source => !attachments.IsNullOrEmpty() ?
                !attachments.Any(attachment => attachment.Id.HasValue ?
                        attachment.Id.Value.Equals(source.Id) : false) : true)
                .ToList();

            // Remove the attachments
            if (!removeAttachments.IsNullOrEmpty())
                foreach (var record in removeAttachments)
                    await _attachmentService.DeleteAttachmentAsync(record.Id);

            await UploadRelatedAttachmentsAsync(id, attachments);
        }
    }
}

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

namespace Coengineer.Portal.Administration.Domain
{
    public class ProcurementService
        : EntityServiceBase<AdministrationDbContext>, IProcurementService
    {
        private readonly IEventBus _eventBus;
        private readonly IApprovalService _approvalService;
        private readonly ICompanyService _companyService;
        private readonly IAttachmentService _attachmentService;

        public ProcurementService(
            AdministrationDbContext context,
            IMapper mapper,
            IEventBus eventBus,
            IApprovalService approvalService,
            ICompanyService companyService,
            IAttachmentService attachmentService)
            : base(context, context.UserContext, mapper)
        {
            _approvalService = approvalService;
            _companyService = companyService;
            _attachmentService = attachmentService;
            _eventBus = eventBus;
        }

        public async Task<Response<List<ProcurementDto>>> GetProcurementsAsync(Request<ProcurementsCriteria> request)
        {
            var queryRequest = new GetProcurementsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<List<ProcurementDto>>
                    .DatabaseRequestError(queryResult.ErrorMessage);

            var mappedEntity = Mapper.Map<List<ProcurementDto>>(queryResult.Data);
            await GetProcurementStatusesAsync(mappedEntity);

            if (!request.Criteria.Statuses.IsNullOrEmpty())
                mappedEntity = mappedEntity
                    .Where(entity => request.Criteria.Statuses.Contains(entity.Status))
                    .ToList();

            return Response<List<ProcurementDto>>.Success(mappedEntity);
        }

        public async Task<Response<ProcurementDto>> GetProcurementAsync(Guid id)
        {
            var criteria = new ProcurementsCriteria()
            {
                Id = id,
                IncludeDetails = true,
            };
            var queryRequest = new GetProcurementsQuery(DbContext, new Request<ProcurementsCriteria>(criteria));
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Data.IsNullOrEmpty())
                return Response<ProcurementDto>.DatabaseRequestError(queryResult.ErrorMessage);

            var mappedEntity = Mapper.Map<ProcurementDto>(queryResult.Data.FirstOrDefault());
            
            await UpdateTaxPercentAsync(mappedEntity);
            await GetProcurementStatusAsync(mappedEntity);
            await GetRelatedAttachmentsAsync(mappedEntity);

            return Response<ProcurementDto>.Success(mappedEntity, queryResult.TotalCount);
        }

        public async Task<Response<ProcurementDto>> CreateProcurementAsync(ProcurementCreate createPayload)
        {
            var validationErrors = ValidateProperties(createPayload);
            if (!validationErrors.IsNullOrEmpty())
                return Response<ProcurementDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));

            var entity = Mapper.Map<Procurement>(createPayload);

            var request = new CreateEntitiesCommand<Procurement>(DbContext, entity);
            var response = await request.ExecuteAsync();
            if (response.Failed)
                return Response<ProcurementDto>
                    .DatabaseRequestError(response.ErrorMessage);

            var record = response.Data.FirstOrDefault();
            if (createPayload.Delivery != null)
            {
                var deliveryEntity = Mapper.Map<Delivery>(record.Delivery);
                deliveryEntity.EntityId = response.Data.FirstOrDefault().Id;
                deliveryEntity.EntityType = EntityType.Procurement;

                var deliveryRequest = new UpdateEntitiesCommand<Delivery>(DbContext, deliveryEntity);
                var deliveryResponse = await deliveryRequest.ExecuteAsync();
                if (deliveryResponse.Failed)
                    return Response<ProcurementDto>.DatabaseRequestError(deliveryResponse.ErrorMessage);

                record.Delivery = deliveryResponse.Data.FirstOrDefault();
            }

            if (createPayload.Vendor != null)
            {
                var vendorEntity = Mapper.Map<Vendor>(record.Vendor);
                vendorEntity.EntityId = response.Data.FirstOrDefault().Id;
                vendorEntity.EntityType = EntityType.Procurement;

                var vendorRequest = new UpdateEntitiesCommand<Vendor>(DbContext, vendorEntity);
                var vendorResponse = await vendorRequest.ExecuteAsync();
                if (vendorResponse.Failed)
                    return Response<ProcurementDto>
                        .DatabaseRequestError(vendorResponse.ErrorMessage);

                record.Vendor = vendorResponse.Data.FirstOrDefault();
            }

            // Dispatch the creation of approval history
            var eventPayload = new ExecuteApprovalActionEvent()
            {
                ExecutorUserId = UserContext.UserId,
                Requests = new List<ApprovalActionRequestDto>()
                {
                    ApprovalActionRequestDto.CreateDraftRequest(
                        UserContext.UserId,
                        record.Id,
                        record.EntityId,
                        EntityType.Procurement)
                }
            };
            _eventBus.Publish(eventPayload);

            var mappedEntity = Mapper.Map<ProcurementDto>(record);
            mappedEntity.Status = ApprovalStatus.Drafted;

            await UploadRelatedAttachmentsAsync(mappedEntity, createPayload.Vendor);

            return Response<ProcurementDto>.Success(mappedEntity);
        }

        public async Task<Response<ProcurementDto>> UpdateProcurementAsync(
            Guid id,
            ProcurementUpdateDto updatePayload)
        {
            var validationErrors = ValidateProperties(updatePayload);
            if (!validationErrors.IsNullOrEmpty())
                return Response<ProcurementDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));

            var request = new Request<ProcurementsCriteria>(
                new ProcurementsCriteria() { Id = id, IncludeDetails = true });

            var queryRequest = new GetProcurementsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<ProcurementDto>.DatabaseRequestError(queryResult.ErrorMessage);

            if (queryResult.Data.IsNullOrEmpty())
                return Response<ProcurementDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, id));

            var procurement = queryResult.Data.FirstOrDefault();
            Mapper.Map(updatePayload, procurement);

            if (procurement.Delivery != null)
            {
                procurement.Delivery.EntityId = procurement.Id;
                procurement.Delivery.EntityType = EntityType.Procurement;
            }

            if (procurement.Vendor != null)
            {
                procurement.Vendor.EntityId = procurement.Id;
                procurement.Vendor.EntityType = EntityType.Procurement;
            }
            //await UpdateRelatedAttachmentsAsync(procurement, updatePayload.Vendor);

            var updateRequest = new UpdateEntitiesCommand<Procurement>(DbContext, procurement);
            var response = await updateRequest.ExecuteAsync();
            if (response.Failed)
                return Response<ProcurementDto>
                    .DatabaseRequestError(response.ErrorMessage);

            // Dispatch the creation of approval history
            var record = response.Data.FirstOrDefault();
            var eventPayload = new ExecuteApprovalActionEvent()
            {
                ExecutorUserId = UserContext.UserId,
                Requests = new List<ApprovalActionRequestDto>()
                {
                    ApprovalActionRequestDto.CreateDraftRequest(
                        UserContext.UserId,
                        record.Id,
                        record.EntityId,
                        EntityType.Procurement)
                }
            };
            _eventBus.Publish(eventPayload);

            var mappedEntity = Mapper.Map<ProcurementDto>(response.Data.FirstOrDefault());
            mappedEntity.Status = ApprovalStatus.Drafted;

            await SaveRelatedAttachmentsAsync(mappedEntity, updatePayload.Vendor);

            return Response<ProcurementDto>.Success(mappedEntity);
        }

        public async Task<Response<ProcurementDto>> CloneProcurementAsync(
            Guid id,
            ProcurementCloneDto payload)
        {
            var criteria = new ProcurementsCriteria()
            {
                Id = id,
                IncludeDetails = true,
            };
            var queryRequest = new GetProcurementsQuery(DbContext, new Request<ProcurementsCriteria>(criteria));
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Data.IsNullOrEmpty())
                return Response<ProcurementDto>.DatabaseRequestError(queryResult.ErrorMessage);

            var copyData = queryResult.Data.FirstOrDefault();
            var createPayload = Mapper.Map<ProcurementCreate>(copyData);
            createPayload.OrderNo = payload.OrderNo;

            var createResponse = await CreateProcurementAsync(createPayload);
            if (createResponse.Succeeded && !copyData.ProcurementItems.IsNullOrEmpty())
            {
                var itemCreatePayload = Mapper.Map<List<ProcurementItemCreateDto>>(copyData.ProcurementItems);
                var itemCreateResponse = await CreateProcurementItemAsync(createResponse.Data.Id, itemCreatePayload);
                if (!itemCreateResponse.Failed && !itemCreateResponse.Data.IsNullOrEmpty())
                    createResponse.Data.ProcurementItems = itemCreateResponse.Data;
            }

            return createResponse;
        }

        public async Task<Response<List<ProcurementItemDto>>> GetProcurementItemsAsync(Guid procurementId)
        {
            var criteria = new ProcurementItemsCriteria()
            {
                ProcurementId = procurementId,
            };

            var queryRequest = new GetProcurementItemsQuery(DbContext,
                new Request<ProcurementItemsCriteria>(criteria));
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<List<ProcurementItemDto>>.DatabaseRequestError(queryResult.ErrorMessage);

            var mappedEntities = Mapper.Map<List<ProcurementItemDto>>(queryResult.Data);
            return Response<List<ProcurementItemDto>>.Success(mappedEntities, queryResult.TotalCount);
        }

        public async Task<Response<ProcurementItemDto>> GetProcurementItemAsync(Guid procurementId, Guid itemId)
        {
            var criteria = new ProcurementItemsCriteria()
            {
                ProcurementId = procurementId,
                Id = itemId,
            };

            var queryRequest = new GetProcurementItemsQuery(DbContext,
                new Request<ProcurementItemsCriteria>(criteria));
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Data.IsNullOrEmpty())
                return Response<ProcurementItemDto>
                    .DatabaseRequestError(queryResult.ErrorMessage);

            var mappedEntities = Mapper.Map<ProcurementItemDto>(queryResult.Data.FirstOrDefault());
            return Response<ProcurementItemDto>.Success(mappedEntities, queryResult.TotalCount);
        }

        public async Task<Response<ProcurementItemDto>> CreateProcurementItemAsync(
            Guid procurementId,
            ProcurementItemCreateDto payload)
        {
            payload.ProcurementId = procurementId;

            var validationErrors = ValidateProperties(payload);
            if (!validationErrors.IsNullOrEmpty())
                return Response<ProcurementItemDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));

            var entity = Mapper.Map<ProcurementItem>(payload);

            var request = new CreateEntitiesCommand<ProcurementItem>(DbContext, entity);
            var response = await request.ExecuteAsync();
            if (response.Failed)
                return Response<ProcurementItemDto>
                    .DatabaseRequestError(response.ErrorMessage);

            var mappedEntity = Mapper.Map<ProcurementItemDto>(response.Data.FirstOrDefault());
            return Response<ProcurementItemDto>.Success(mappedEntity);
        }

        public async Task<Response<List<ProcurementItemDto>>> CreateProcurementItemAsync(
            Guid procurementId,
            List<ProcurementItemCreateDto> payload)
        {
            foreach(var record in payload)
                record.ProcurementId = procurementId;

            var validationErrors = ValidateProperties(payload);
            if (!validationErrors.IsNullOrEmpty())
                return Response<List<ProcurementItemDto>>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));

            var entity = Mapper.Map<List<ProcurementItem>>(payload);

            var request = new CreateEntitiesCommand<ProcurementItem>(DbContext, entity.ToArray());
            var response = await request.ExecuteAsync();
            if (response.Failed)
                return Response<List<ProcurementItemDto>>
                    .DatabaseRequestError(response.ErrorMessage);

            var mappedEntity = Mapper.Map<List<ProcurementItemDto>>(response.Data);
            return Response<List<ProcurementItemDto>>.Success(mappedEntity);
        }

        public async Task<Response<ProcurementItemDto>> UpdateProcurementItemAsync(
            Guid procurementId,
            Guid itemId,
            ProcurementItemUpdateDto payload)
        {
            var validationErrors = ValidateProperties(payload);
            if (!validationErrors.IsNullOrEmpty())
                return Response<ProcurementItemDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));

            var request = new Request<ProcurementItemsCriteria>(
                new ProcurementItemsCriteria() { ProcurementId = procurementId, Id = itemId });

            var queryRequest = new GetProcurementItemsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<ProcurementItemDto>
                    .DatabaseRequestError(queryResult.ErrorMessage);

            if (queryResult.Data.IsNullOrEmpty())
                return Response<ProcurementItemDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, itemId));

            var procurementDetails = queryResult.Data.FirstOrDefault();
            Mapper.Map(payload, procurementDetails);

            var updateRequest = new UpdateEntitiesCommand<ProcurementItem>(DbContext, procurementDetails);
            var response = await updateRequest.ExecuteAsync();
            if (response.Failed)
                return Response<ProcurementItemDto>
                    .DatabaseRequestError(response.ErrorMessage);

            var mappedEntity = Mapper.Map<ProcurementItemDto>(response.Data.FirstOrDefault());
            return Response<ProcurementItemDto>.Success(mappedEntity);
        }

        public async Task<Response<ProcurementItemDto>> DeleteProcurementItemAsync(Guid id)
        {
            var request = new Request<ProcurementItemsCriteria>(
                new ProcurementItemsCriteria() { Id = id });

            var queryRequest = new GetProcurementItemsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<ProcurementItemDto>
                    .DatabaseRequestError(queryResult.ErrorMessage);

            if (queryResult.Data.IsNullOrEmpty())
                return Response<ProcurementItemDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, id));

            var procurementDetails = queryResult.Data.FirstOrDefault();
            var updateRequest = new DeleteEntitiesCommand<ProcurementItem>(DbContext, procurementDetails);
            var response = await updateRequest.ExecuteAsync();
            if (response.Failed)
                return Response<ProcurementItemDto>
                    .DatabaseRequestError(response.ErrorMessage);

            var mappedEntity = Mapper.Map<ProcurementItemDto>(response.Data.FirstOrDefault());
            return Response<ProcurementItemDto>.Success(mappedEntity);
        }

        private async Task GetProcurementStatusesAsync(List<ProcurementDto> procurements)
        {
            if (procurements.IsNullOrEmpty())
                return;

            var approvalStatusRequests = procurements
                .Select(entity => new ApprovalStatusRequestDto()
                    {
                        EntityId = entity.Id,
                        EntityType = EntityType.Procurement,
                        EntityParentId = entity.EntityId
                    });

            var approvalStatusResponse = await _approvalService.GetApprovalStatusesAsync(
                new ApprovalStatusesRequestDto() { Data = approvalStatusRequests.ToList() });
            if (approvalStatusResponse.Succeeded && !approvalStatusResponse.Data.IsNullOrEmpty())
                procurements.ForEach(entity =>
                    {
                        var approvalStatus = approvalStatusResponse.Data
                            .Where(status => status.EntityId.Equals(entity.Id))
                            .FirstOrDefault();
                        entity.Status = approvalStatus?.Status ?? ApprovalStatus.None;
                        entity.ApprovalProcessor = approvalStatus?.ApprovalProcessor;
                    });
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

            procurement.Status = approvalStatusResponse.Data?.Status ?? ApprovalStatus.None;
            procurement.ApprovalProcessor = approvalStatusResponse.Data?.ApprovalProcessor;
        }

        private async Task UpdateTaxPercentAsync(ProcurementDto procurement)
        {
            var companySettingResponse = await _companyService.GetCompanySettingsAsync();
            var taxSetting = companySettingResponse.Data?
                .SelectMany(category => category.Settings)
                .FirstOrDefault(setting => setting.Code.Equals(SettingConstants.CompanyProcurementDefaultTaxPercentage))
                ?.Value;
            if (!Equals(taxSetting, null) &&
                int.TryParse(taxSetting, out var percentage))
                procurement.TaxPercent = percentage;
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
            ProcurementDto procurement,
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
            procurement.Vendor.Attachments = attachmentResponse.Data;
        }

        private async Task SaveRelatedAttachmentsAsync(
            ProcurementDto procurement,
            VendorSaveDto vendor)
        {
            await GetRelatedAttachmentsAsync(procurement);

            // Determine removed attachments
            var attachmentList = vendor?.Attachments;
            var allAttachments = procurement.Vendor.Attachments;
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

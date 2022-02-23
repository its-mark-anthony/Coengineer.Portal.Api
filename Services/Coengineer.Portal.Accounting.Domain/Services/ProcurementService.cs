using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Accounting.DataLayer;
using Coengineer.Portal.Shared;
using Coengineer.Portal.EventBus;

namespace Coengineer.Portal.Accounting.Domain
{
    public class ProcurementService
        : EntityServiceBase<AccountingDbContext>, IProcurementService
    {
        private readonly IEventBus _eventBus;

        public ProcurementService(
            AccountingDbContext context,
            IMapper mapper,
            IEventBus eventBus)
            : base(context, context.UserContext, mapper)
        {
            _eventBus = eventBus;
        }

        public async Task<Response<List<ProcurementDto>>> GetProcurementsAsync(Request<ProcurementsCriteria> request)
        {
            request.Criteria.IncludeDetails = true;

            var queryRequest = new GetProcurementsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<List<ProcurementDto>>
                    .DatabaseRequestError(queryResult.ErrorMessage);

            var mappedEntity = Mapper.Map<List<ProcurementDto>>(queryResult.Data);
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

            var mappedEntities = Mapper.Map<ProcurementDto>(queryResult.Data.FirstOrDefault());
            return Response<ProcurementDto>.Success(mappedEntities, queryResult.TotalCount);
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
            var entityResponse = await GetProcurementAsync(record.Id);
            var eventPayload = new ExecuteApprovalActionEvent()
            {
                ExecutorUserId = UserContext.UserId,
                Requests = new List<ApprovalActionRequestDto>()
                {
                    ApprovalActionRequestDto.CreateDraftRequest(
                        UserContext.UserId,
                        entityResponse.Data.Id,
                        entityResponse.Data.EntityId,
                        EntityType.Procurement)
                }
            };
            _eventBus.Publish(eventPayload);

            var mappedEntity = Mapper.Map<ProcurementDto>(record);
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

            if (createPayload.Vendor != null)
                createPayload.Vendor.Id = Guid.Empty;

            if (createPayload.Delivery != null)
                createPayload.Delivery.Id = Guid.Empty;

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
    }
}

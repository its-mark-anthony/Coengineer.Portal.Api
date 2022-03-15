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

namespace Coengineer.Portal.Administration.Domain
{
    public class ClientEngagementService
        : EntityServiceBase<AdministrationDbContext>, IClientEngagementService
    {

        public ClientEngagementService(
            AdministrationDbContext context,
            IMapper mapper)
            : base(context, context.UserContext, mapper)
        {
        }

        public async Task<Response<List<ProjectClientPurchaseOrderDto>>> GetClientPurchaseOrderAsync(
            Guid id,
            Request<ProjectClientPurchaseOrderCriteria> request)
        {
            request.Criteria.ProjectId = id;

            var queryRequest = new GetClientPurchaseOrdersQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<List<ProjectClientPurchaseOrderDto>>
                    .DatabaseRequestError(queryResult.ErrorMessage);

            var mappedEntity = Mapper.Map<List<ProjectClientPurchaseOrderDto>>(queryResult.Data);
            return Response<List<ProjectClientPurchaseOrderDto>>.Success(mappedEntity);
        }

        public async Task<Response<ProjectClientPurchaseOrderDto>> GetClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId)
        {
            var request = new Request<ProjectClientPurchaseOrderCriteria>(
                new ProjectClientPurchaseOrderCriteria() { Id = purchaseOrderId });

            var queryRequest = new GetClientPurchaseOrdersQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Data.IsNullOrEmpty())
                return Response<ProjectClientPurchaseOrderDto>
                    .DatabaseRequestError(queryResult.ErrorMessage);

            var mappedEntity = Mapper.Map<ProjectClientPurchaseOrderDto>(queryResult.Data.FirstOrDefault());
            return Response<ProjectClientPurchaseOrderDto>.Success(mappedEntity);
        }

        public async Task<Response<ProjectClientPurchaseOrderDto>> CreateClientPurchaseOrderAsync(
            Guid id,
            ProjectClientPurchaseOrderCreateDto createPayload)
        {
            var validationErrors = ValidateProperties(createPayload);
            if (!validationErrors.IsNullOrEmpty())
                return Response<ProjectClientPurchaseOrderDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));

            var entity = Mapper.Map<ProjectClientEngagementPurchaseOrder>(createPayload);
            entity.ClientEngagement = new ProjectClientEngagement()
            {
                ProjectId = id,
                Type = ClientEngagementType.PurchaseOrder
            };

            var request = new CreateEntitiesCommand<ProjectClientEngagementPurchaseOrder>(DbContext, entity);
            var response = await request.ExecuteAsync();
            if (response.Failed)
                return Response<ProjectClientPurchaseOrderDto>
                    .DatabaseRequestError(response.ErrorMessage);

            var mappedEntity = Mapper.Map<ProjectClientPurchaseOrderDto>(response.Data.FirstOrDefault());
            return Response<ProjectClientPurchaseOrderDto>.Success(mappedEntity);
        }

        public async Task<Response<ProjectClientPurchaseOrderDto>> UpdateClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId,
            ProjectClientPurchaseOrderUpdateDto updatePayload)
        {
            var validationErrors = ValidateProperties(updatePayload);
            if (!validationErrors.IsNullOrEmpty())
                return Response<ProjectClientPurchaseOrderDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));

            var request = new Request<ProjectClientPurchaseOrderCriteria>(
                new ProjectClientPurchaseOrderCriteria() { Id = purchaseOrderId });

            var queryRequest = new GetClientPurchaseOrdersQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<ProjectClientPurchaseOrderDto>
                    .DatabaseRequestError(queryResult.ErrorMessage);

            if (queryResult.Data.IsNullOrEmpty())
                return Response<ProjectClientPurchaseOrderDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, purchaseOrderId));

            var purchaseOrder = queryResult.Data.FirstOrDefault();
            Mapper.Map(updatePayload, purchaseOrder);

            var updateRequest = new UpdateEntitiesCommand<ProjectClientEngagementPurchaseOrder>(DbContext, purchaseOrder);
            var response = await updateRequest.ExecuteAsync();
            if (response.Failed)
                return Response<ProjectClientPurchaseOrderDto>
                    .DatabaseRequestError(response.ErrorMessage);

            var mappedEntity = Mapper.Map<ProjectClientPurchaseOrderDto>(response.Data.FirstOrDefault());
            return Response<ProjectClientPurchaseOrderDto>.Success(mappedEntity);
        }

        public async Task<Response<ProjectClientPurchaseOrderDto>> DeleteClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId)
        {
            var request = new Request<ProjectClientPurchaseOrderCriteria>(
                new ProjectClientPurchaseOrderCriteria()
                {
                    Id = purchaseOrderId,
                    ProjectId = id
                });

            var queryRequest = new GetClientPurchaseOrdersQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<ProjectClientPurchaseOrderDto>
                    .DatabaseRequestError(queryResult.ErrorMessage);

            if (queryResult.Data.IsNullOrEmpty())
                return Response<ProjectClientPurchaseOrderDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, id));

            var deleteRequest = new DeleteEntitiesCommand<ProjectClientEngagementPurchaseOrder>(DbContext,
                queryResult.Data.FirstOrDefault());
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
                return Response<ProjectClientPurchaseOrderDto>
                    .DatabaseRequestError(deleteResult.ErrorMessage);

            var deleteParentRequest = new DeleteEntitiesCommand<ProjectClientEngagement>(DbContext,
                deleteResult.Data.FirstOrDefault().ClientEngagement);
            var deleteParentResult = await deleteParentRequest.ExecuteAsync();
            if (deleteResult.Failed)
                return Response<ProjectClientPurchaseOrderDto>
                    .DatabaseRequestError(deleteParentResult.ErrorMessage);

            var mappedEntity = Mapper.Map<ProjectClientPurchaseOrderDto>(deleteResult.Data.FirstOrDefault());
            return Response<ProjectClientPurchaseOrderDto>.Success(mappedEntity);
        }

        public async Task<Response<List<ProjectClientContractDto>>> GetClientContractAsync(
            Guid id,
            Request<ProjectClientContractCriteria> request)
        {
            request.Criteria.ProjectId = id;

            var queryRequest = new GetClientContractsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<List<ProjectClientContractDto>>
                    .DatabaseRequestError(queryResult.ErrorMessage);

            var mappedEntity = Mapper.Map<List<ProjectClientContractDto>>(queryResult.Data);
            return Response<List<ProjectClientContractDto>>.Success(mappedEntity);
        }

        public async Task<Response<ProjectClientContractDto>> GetClientContractAsync(
            Guid id,
            Guid contractId)
        {
            var request = new Request<ProjectClientContractCriteria>(
                new ProjectClientContractCriteria() { Id = contractId });

            var queryRequest = new GetClientContractsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Data.IsNullOrEmpty())
                return Response<ProjectClientContractDto>
                    .DatabaseRequestError(queryResult.ErrorMessage);

            var mappedEntity = Mapper.Map<ProjectClientContractDto>(queryResult.Data.FirstOrDefault());
            return Response<ProjectClientContractDto>.Success(mappedEntity);
        }

        public async Task<Response<ProjectClientContractDto>> CreateClientContractAsync(
            Guid id,
            ProjectClientContractCreateDto createPayload)
        {
            var validationErrors = ValidateProperties(createPayload);
            if (!validationErrors.IsNullOrEmpty())
                return Response<ProjectClientContractDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));

            var entity = Mapper.Map<ProjectClientEngagementContract>(createPayload);
            entity.ClientEngagement = new ProjectClientEngagement()
            {
                ProjectId = id,
                Type = ClientEngagementType.Contract
            };

            var request = new CreateEntitiesCommand<ProjectClientEngagementContract>(DbContext, entity);
            var response = await request.ExecuteAsync();
            if (response.Failed)
                return Response<ProjectClientContractDto>
                    .DatabaseRequestError(response.ErrorMessage);

            var record = response.Data.FirstOrDefault();

            var mappedEntity = Mapper.Map<ProjectClientContractDto>(record);
            return Response<ProjectClientContractDto>.Success(mappedEntity);
        }

        public async Task<Response<ProjectClientContractDto>> UpdateClientContractAsync(
            Guid id,
            Guid contractId,
            ProjectClientContractUpdateDto updatePayload)
        {
            var validationErrors = ValidateProperties(updatePayload);
            if (!validationErrors.IsNullOrEmpty())
                return Response<ProjectClientContractDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));

            var request = new Request<ProjectClientContractCriteria>(
                new ProjectClientContractCriteria() { Id = contractId });

            var queryRequest = new GetClientContractsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<ProjectClientContractDto>
                    .DatabaseRequestError(queryResult.ErrorMessage);

            if (queryResult.Data.IsNullOrEmpty())
            {
                return Response<ProjectClientContractDto>
                    .UnprocessableEntityError(Resource.GetString(CoreResource.EntityNotFound, contractId));
            }

            var contract = queryResult.Data.FirstOrDefault();
            Mapper.Map(updatePayload, contract);

            var updateRequest = new UpdateEntitiesCommand<ProjectClientEngagementContract>(DbContext, contract);
            var response = await updateRequest.ExecuteAsync();
            if (response.Failed)
                return Response<ProjectClientContractDto>
                    .DatabaseRequestError(response.ErrorMessage);

            var mappedEntity = Mapper.Map<ProjectClientContractDto>(response.Data.FirstOrDefault());
            return Response<ProjectClientContractDto>.Success(mappedEntity);
        }

        public async Task<Response<ProjectClientContractDto>> DeleteClientContractAsync(
            Guid id,
            Guid contractId)
        {
            var request = new Request<ProjectClientContractCriteria>(
                new ProjectClientContractCriteria()
                {
                    Id = contractId,
                    ProjectId = id
                });

            var queryRequest = new GetClientContractsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<ProjectClientContractDto>
                    .DatabaseRequestError(queryResult.ErrorMessage);

            if (queryResult.Data.IsNullOrEmpty())
                return Response<ProjectClientContractDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, id));

            var deleteRequest = new DeleteEntitiesCommand<ProjectClientEngagementContract>(DbContext,
                queryResult.Data.FirstOrDefault());
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
                return Response<ProjectClientContractDto>
                    .DatabaseRequestError(deleteResult.ErrorMessage);

            var deleteParentRequest = new DeleteEntitiesCommand<ProjectClientEngagement>(DbContext,
                deleteResult.Data.FirstOrDefault().ClientEngagement);
            var deleteParentResult = await deleteParentRequest.ExecuteAsync();
            if (deleteResult.Failed)
                return Response<ProjectClientContractDto>
                    .DatabaseRequestError(deleteParentResult.ErrorMessage);

            var mappedEntity = Mapper.Map<ProjectClientContractDto>(deleteResult.Data.FirstOrDefault());
            return Response<ProjectClientContractDto>.Success(mappedEntity);
        }
    }
}

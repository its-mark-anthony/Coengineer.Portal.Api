using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.DataLayer;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Project.Domain
{
    public class ClientEngagementService
        : EntityServiceBase<ProjectDbContext>, IClientEngagementService
    {

        public ClientEngagementService(
            ProjectDbContext context,
            IMapper mapper)
            : base(context, context.UserContext, mapper)
        {
        }

        public async Task<Response<List<ClientPurchaseOrderDto>>> GetClientPurchaseOrderAsync(Guid id,
            Request<ClientPurchaseOrderCriteria> request)
        {
            request.Criteria.ProjectId = id;

            var queryRequest = new GetClientPurchaseOrdersQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                return Response<List<ClientPurchaseOrderDto>>.DatabaseRequestError(queryResult.ErrorMessage);
            }

            var mappedEntity = Mapper.Map<List<ClientPurchaseOrderDto>>(queryResult.Data);
            return Response<List<ClientPurchaseOrderDto>>.Success(mappedEntity);
        }

        public async Task<Response<ClientPurchaseOrderDto>> GetClientPurchaseOrderAsync(Guid id, Guid purchaseOrderId)
        {
            var request = new Request<ClientPurchaseOrderCriteria>(
                new ClientPurchaseOrderCriteria()
                {
                    Id = purchaseOrderId
                });

            var queryRequest = new GetClientPurchaseOrdersQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Data.IsNullOrEmpty())
            {
                return Response<ClientPurchaseOrderDto>.DatabaseRequestError(queryResult.ErrorMessage);
            }

            var mappedEntity = Mapper.Map<ClientPurchaseOrderDto>(queryResult.Data.FirstOrDefault());
            return Response<ClientPurchaseOrderDto>.Success(mappedEntity);
        }

        public async Task<Response<ClientPurchaseOrderDto>> CreateClientPurchaseOrderAsync(Guid id,
            ClientPurchaseOrderCreateDto createPayload)
        {
            var validationErrors = ValidateProperties(createPayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                return Response<ClientPurchaseOrderDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));
            }

            var entity = Mapper.Map<ClientEngagementPurchaseOrder>(createPayload);
            entity.ClientEngagement = new ClientEngagement()
            {
                ProjectId = id,
                Type = ClientEngagementType.PurchaseOrder
            };

            var request = new CreateEntitiesCommand<ClientEngagementPurchaseOrder>(DbContext, entity);
            var response = await request.ExecuteAsync();
            if (response.Failed)
            {
                return Response<ClientPurchaseOrderDto>.DatabaseRequestError(response.ErrorMessage);
            }
            var record = response.Data.FirstOrDefault();

            var mappedEntity = Mapper.Map<ClientPurchaseOrderDto>(record);
            return Response<ClientPurchaseOrderDto>.Success(mappedEntity);
        }

        public async Task<Response<ClientPurchaseOrderDto>> UpdateClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId,
            ClientPurchaseOrderUpdateDto updatePayload)
        {
            var validationErrors = ValidateProperties(updatePayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                return Response<ClientPurchaseOrderDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));
            }

            var request = new Request<ClientPurchaseOrderCriteria>(
                new ClientPurchaseOrderCriteria() { Id = purchaseOrderId });

            var queryRequest = new GetClientPurchaseOrdersQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                return Response<ClientPurchaseOrderDto>.DatabaseRequestError(queryResult.ErrorMessage);
            }

            if (queryResult.Data.IsNullOrEmpty())
            {
                return Response<ClientPurchaseOrderDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, purchaseOrderId));
            }

            var purchaseOrder = queryResult.Data.FirstOrDefault();
            Mapper.Map(updatePayload, purchaseOrder);

            var updateRequest = new UpdateEntitiesCommand<ClientEngagementPurchaseOrder>(DbContext, purchaseOrder);
            var response = await updateRequest.ExecuteAsync();
            if (response.Failed)
            {
                return Response<ClientPurchaseOrderDto>.DatabaseRequestError(response.ErrorMessage);
            }

            var mappedEntity = Mapper.Map<ClientPurchaseOrderDto>(response.Data.FirstOrDefault());
            return Response<ClientPurchaseOrderDto>.Success(mappedEntity);
        }

        public async Task<Response<ClientPurchaseOrderDto>> DeleteClientPurchaseOrderAsync(Guid id, Guid purchaseOrderId)
        {
            var request = new Request<ClientPurchaseOrderCriteria>(
                new ClientPurchaseOrderCriteria()
                {
                    Id = purchaseOrderId,
                    ProjectId = id
                });

            var queryRequest = new GetClientPurchaseOrdersQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                return Response<ClientPurchaseOrderDto>.DatabaseRequestError(queryResult.ErrorMessage);
            }

            if (queryResult.Data.IsNullOrEmpty())
            {
                return Response<ClientPurchaseOrderDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            var deleteRequest = new DeleteEntitiesCommand<ClientEngagementPurchaseOrder>(DbContext,
                queryResult.Data.FirstOrDefault());
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
            {
                return Response<ClientPurchaseOrderDto>.DatabaseRequestError(deleteResult.ErrorMessage);
            }

            var deleteParentRequest = new DeleteEntitiesCommand<ClientEngagement>(DbContext,
                deleteResult.Data.FirstOrDefault().ClientEngagement);
            var deleteParentResult = await deleteParentRequest.ExecuteAsync();
            if (deleteResult.Failed)
            {
                return Response<ClientPurchaseOrderDto>.DatabaseRequestError(deleteParentResult.ErrorMessage);
            }

            var mappedEntity = Mapper.Map<ClientPurchaseOrderDto>(deleteResult.Data.FirstOrDefault());
            return Response<ClientPurchaseOrderDto>.Success(mappedEntity);
        }

        public async Task<Response<List<ClientContractDto>>> GetClientContractAsync(Guid id,
            Request<ClientContractCriteria> request)
        {
            request.Criteria.ProjectId = id;

            var queryRequest = new GetClientContractsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                return Response<List<ClientContractDto>>.DatabaseRequestError(queryResult.ErrorMessage);
            }

            var mappedEntity = Mapper.Map<List<ClientContractDto>>(queryResult.Data);
            return Response<List<ClientContractDto>>.Success(mappedEntity);
        }

        public async Task<Response<ClientContractDto>> GetClientContractAsync(Guid id, Guid contractId)
        {
            var request = new Request<ClientContractCriteria>(new ClientContractCriteria() { Id = contractId });

            var queryRequest = new GetClientContractsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Data.IsNullOrEmpty())
            {
                return Response<ClientContractDto>.DatabaseRequestError(queryResult.ErrorMessage);
            }

            var mappedEntity = Mapper.Map<ClientContractDto>(queryResult.Data.FirstOrDefault());
            return Response<ClientContractDto>.Success(mappedEntity);
        }

        public async Task<Response<ClientContractDto>> CreateClientContractAsync(Guid id,
            ClientContractCreateDto createPayload)
        {
            var validationErrors = ValidateProperties(createPayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                return Response<ClientContractDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));
            }

            var entity = Mapper.Map<ClientEngagementContract>(createPayload);
            entity.ClientEngagement = new ClientEngagement()
            {
                ProjectId = id,
                Type = ClientEngagementType.Contract
            };

            var request = new CreateEntitiesCommand<ClientEngagementContract>(DbContext, entity);
            var response = await request.ExecuteAsync();
            if (response.Failed)
            {
                return Response<ClientContractDto>.DatabaseRequestError(response.ErrorMessage);
            }
            var record = response.Data.FirstOrDefault();

            var mappedEntity = Mapper.Map<ClientContractDto>(record);
            return Response<ClientContractDto>.Success(mappedEntity);
        }

        public async Task<Response<ClientContractDto>> UpdateClientContractAsync(
                    Guid id,
                    Guid contractId,
                    ClientContractUpdateDto updatePayload)
        {
            var validationErrors = ValidateProperties(updatePayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                return Response<ClientContractDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));
            }

            var request = new Request<ClientContractCriteria>(new ClientContractCriteria() { Id = contractId });

            var queryRequest = new GetClientContractsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                return Response<ClientContractDto>.DatabaseRequestError(queryResult.ErrorMessage);
            }

            if (queryResult.Data.IsNullOrEmpty())
            {
                return Response<ClientContractDto>
                    .UnprocessableEntityError(Resource.GetString(CoreResource.EntityNotFound, contractId));
            }

            var contract = queryResult.Data.FirstOrDefault();
            Mapper.Map(updatePayload, contract);

            var updateRequest = new UpdateEntitiesCommand<ClientEngagementContract>(DbContext, contract);
            var response = await updateRequest.ExecuteAsync();
            if (response.Failed)
            {
                return Response<ClientContractDto>.DatabaseRequestError(response.ErrorMessage);
            }

            var mappedEntity = Mapper.Map<ClientContractDto>(response.Data.FirstOrDefault());
            return Response<ClientContractDto>.Success(mappedEntity);
        }

        public async Task<Response<ClientContractDto>> DeleteClientContractAsync(Guid id, Guid contractId)
        {
            var request = new Request<ClientContractCriteria>(
                new ClientContractCriteria()
                {
                    Id = contractId,
                    ProjectId = id
                });

            var queryRequest = new GetClientContractsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                return Response<ClientContractDto>.DatabaseRequestError(queryResult.ErrorMessage);
            }

            if (queryResult.Data.IsNullOrEmpty())
            {
                return Response<ClientContractDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            var deleteRequest = new DeleteEntitiesCommand<ClientEngagementContract>(DbContext,
                queryResult.Data.FirstOrDefault());
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
            {
                return Response<ClientContractDto>.DatabaseRequestError(deleteResult.ErrorMessage);
            }

            var deleteParentRequest = new DeleteEntitiesCommand<ClientEngagement>(DbContext,
                deleteResult.Data.FirstOrDefault().ClientEngagement);
            var deleteParentResult = await deleteParentRequest.ExecuteAsync();
            if (deleteResult.Failed)
            {
                return Response<ClientContractDto>.DatabaseRequestError(deleteParentResult.ErrorMessage);
            }

            var mappedEntity = Mapper.Map<ClientContractDto>(deleteResult.Data.FirstOrDefault());
            return Response<ClientContractDto>.Success(mappedEntity);
        }
    }
}

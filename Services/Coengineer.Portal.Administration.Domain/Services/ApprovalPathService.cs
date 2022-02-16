using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public class ApprovalPathService :
        EntityServiceBase<AdministrationDbContext>, IApprovalPathService
    {
        private IApprovalService _approvalService;

        public ApprovalPathService(
            AdministrationDbContext context,
            IMapper mapper,
            IApprovalService approvalService)
            : base(context, context.UserContext, mapper)
        {
            _approvalService = approvalService;
        }

        public async Task<Response<ApprovalPathDetailsDto>> GetApprovalPathAsync(Guid id)
        {
            var criteria = new ApprovalPathsCriteria()
            {
                Id = id,
                IncludeApprovalPathItems = true
            };
            var request = new Request<ApprovalPathsCriteria>(criteria);
            var query = new GetApprovalPathsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
                return Response<ApprovalPathDetailsDto>.DatabaseRequestError(response.ErrorMessage);

            var mappedResult = Mapper.Map<ApprovalPathDetailsDto>(response.Data.FirstOrDefault());
            return Response<ApprovalPathDetailsDto>.Success(mappedResult);
        }

        public async Task<Response<List<ApprovalPathDto>>> GetApprovalPathsAsync(
            Request<ApprovalPathsCriteria> request)
        {
            var query = new GetApprovalPathsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
                return Response<List<ApprovalPathDto>>.DatabaseRequestError(response.ErrorMessage);

            var mappedEntities = Mapper.Map<List<ApprovalPathDto>>(response.Data);
            return Response<List<ApprovalPathDto>>.Success(mappedEntities, response.TotalCount);
        }

        public async Task<Response<ApprovalPathDetailsDto>> CreateApprovalPathAsync(
            ApprovalPathCreateDto createEntity)
        {
            var approvalPath = Mapper.Map<ApprovalPathCreateDto, ApprovalPath>(createEntity);
            approvalPath.ApprovalPathItems.ToList().ForEach(approvalPath => approvalPath.IsActive = true);
            UpdateSequenceNumber(approvalPath.ApprovalPathItems);

            var approvalPathCreate = new CreateEntitiesCommand<ApprovalPath>(DbContext, approvalPath);
            var approvalPathResult = await approvalPathCreate.ExecuteAsync();
            if (approvalPathResult.Failed)
                return Response<ApprovalPathDetailsDto>.DatabaseRequestError(approvalPathResult.ErrorMessage);

            var mappedEntity = Mapper.Map<ApprovalPathDetailsDto>(approvalPathResult.Data.FirstOrDefault());
            return Response<ApprovalPathDetailsDto>.Success(mappedEntity);
        }

        public async Task<Response<ApprovalPathDetailsDto>> UpdateApprovalPathAsync(
            Guid id, ApprovalPathUpdateDto updateEntity)
        {
            // Delete the associated approval path items first on the approval path
            var approvalItemCriteria = new ApprovalPathItemsCriteria() { ApprovalPathId = id };
            var dbRequest = new Request<ApprovalPathItemsCriteria>(approvalItemCriteria);
            var approvalItemsQuery = new GetApprovalPathItemsQuery(DbContext, dbRequest);
            var approvalItemsResult = await approvalItemsQuery.ExecuteQueryAsync();
            if (approvalItemsResult.Failed)
                return Response<ApprovalPathDetailsDto>.DatabaseRequestError(approvalItemsResult.ErrorMessage);

            if (!approvalItemsResult.Data.IsNullOrEmpty())
            {
                var approvalItemsDeleteQuery = new DeleteEntitiesCommand<ApprovalPathItem>(
                    DbContext, approvalItemsResult.Data.ToArray());
                await approvalItemsDeleteQuery.ExecuteAsync();
            }

            // Update the corresponding approval-path together with its approval-items
            var request = new Request<ApprovalPathsCriteria>(new ApprovalPathsCriteria() { Id = id });
            var queryRequest = new GetApprovalPathsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<ApprovalPathDetailsDto>.DatabaseRequestError(queryResult.ErrorMessage);
            if (queryResult.Data.IsNullOrEmpty())
                return Response<ApprovalPathDetailsDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, id));

            var approvalPath = Mapper.Map(updateEntity, queryResult.Data.FirstOrDefault());
            approvalPath.ApprovalPathItems.ToList().ForEach(approvalPath => approvalPath.IsActive = true);
            UpdateSequenceNumber(approvalPath.ApprovalPathItems);

            var approvalPathUpdate = new UpdateEntitiesCommand<ApprovalPath>(DbContext, approvalPath);
            var approvalPathResult = await approvalPathUpdate.ExecuteAsync();
            if (approvalPathResult.Failed)
                return Response<ApprovalPathDetailsDto>.DatabaseRequestError(approvalPathResult.ErrorMessage);

            var mappedResult = Mapper.Map<ApprovalPathDetailsDto>(approvalPathResult.Data.FirstOrDefault());
            return Response<ApprovalPathDetailsDto>.Success(mappedResult);
        }

        public async Task<Response<ApprovalPathDetailsDto>> DeleteApprovalPathAsync(Guid entityId)
        {
            return await DeleteEntityAsync<
                ApprovalPath,
                ApprovalPathDetailsDto>(entityId);
        }

        public async Task<Response<List<ApprovalPathItemDto>>> GetApprovalPathItemsAsync(
            Guid approvalPathId,
            Request<ApprovalPathItemsCriteria> request)
        {
            request.Criteria.ApprovalPathId = approvalPathId;
            request.Criteria.SortByOrderNo = true;

            var approvalItemsQuery = new GetApprovalPathItemsQuery(DbContext, request);
            var approvalItemsResult = await approvalItemsQuery.ExecuteQueryAsync();
            if (approvalItemsResult.Failed)
                return Response<List<ApprovalPathItemDto>>.DatabaseRequestError(approvalItemsResult.ErrorMessage);

            var mappedResult = Mapper.Map<IEnumerable<ApprovalPathItemDto>>(approvalItemsResult.Data);
            return Response<List<ApprovalPathItemDto>>.Success(mappedResult.ToList(), approvalItemsResult.TotalCount);
        }

        public async Task<Response<ApprovalPathItemDto>> CreateApprovalPathItemAsync(
            Guid approvalPathId,
            ApprovalPathItemCreateDto payload)
        {
            var sequenceNumber = 0;
            var approvalPathResponse = await GetApprovalPathAsync(approvalPathId);
            if (approvalPathResponse.Succeeded && approvalPathResponse.Data != null)
            {
                sequenceNumber = approvalPathResponse.Data.ApprovalPathItems
                    .Select(item => item.ApprovalOrderNumber)
                    .DefaultIfEmpty(0)
                    .Max() + 1;
            }

            var approvalPathItem = Mapper.Map<ApprovalPathItem>(payload);
            if (Equals(approvalPathItem, null))
                return Response<ApprovalPathItemDto>.DatabaseRequestError(
                    Resource.GetString(CoreResource.EntityNotFound));

            approvalPathItem.ApprovalOrderNumber = sequenceNumber;
            approvalPathItem.ApprovalPathId = approvalPathId;
            approvalPathItem.IsActive = true;

            var approvalPathItemCreate = new CreateEntitiesCommand<ApprovalPathItem>(DbContext, approvalPathItem);
            var approvalPathItemResult = await approvalPathItemCreate.ExecuteAsync();
            if (approvalPathItemResult.Failed)
                return Response<ApprovalPathItemDto>.DatabaseRequestError(approvalPathItemResult.ErrorMessage);

            var mappedResult = Mapper.Map<ApprovalPathItemDto>(
                approvalPathItemResult.Data.FirstOrDefault());
            return Response<ApprovalPathItemDto>.Success(mappedResult);
        }

        public async Task<Response<ApprovalPathItemDto>> UpdateApprovalPathItemAsync(
            Guid id,
            Guid itemId,
            ApprovalPathItemUpdateDto payload)
        {
            var request = new Request<ApprovalPathsCriteria>(new ApprovalPathsCriteria() {
                Id = id,
                IncludeApprovalPathItems = true
            });
            var query = new GetApprovalPathsQuery(DbContext, request);
            var queryResponse = await query.ExecuteQueryAsync();
            if (queryResponse.Failed)
                return Response<ApprovalPathItemDto>.DatabaseRequestError(queryResponse.ErrorMessage);
            if (queryResponse.Data.IsNullOrEmpty())
                return Response<ApprovalPathItemDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, id));

            var approvalPath = queryResponse.Data.FirstOrDefault();
            var approvalPathItem = approvalPath.ApprovalPathItems
                .FirstOrDefault(item => item.IsActive && item.Id == itemId);
            if (approvalPathItem == null)
                return Response<ApprovalPathItemDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, itemId));

            approvalPathItem.Approver = null;
            Mapper.Map(payload, approvalPathItem);

            var command = new UpdateEntitiesCommand<ApprovalPathItem>(DbContext, approvalPathItem);
            var commandResponse = await command.ExecuteAsync();
            if (commandResponse.Failed)
                return Response<ApprovalPathItemDto>.DatabaseRequestError(queryResponse.ErrorMessage);

            var updatedItem = Mapper.Map<ApprovalPathItemDto>(commandResponse.Data.FirstOrDefault());
            return Response<ApprovalPathItemDto>.Success(updatedItem);
        }

        public async Task<Response<ApprovalPathItemDto>> DeleteApprovalPathItemAsync(
            Guid approvalPathId,
            Guid approvalPathItemId)
        {
            var approvalItemCriteria = new ApprovalPathItemsCriteria()
            {
                Id = approvalPathItemId,
                ApprovalPathId = approvalPathId
            };
            var dbRequest = new Request<ApprovalPathItemsCriteria>(approvalItemCriteria);

            var approvalItemsQuery = new GetApprovalPathItemsQuery(DbContext, dbRequest);
            var approvalItemsResult = await approvalItemsQuery.ExecuteQueryAsync();
            if (approvalItemsResult.Failed)
                return Response<ApprovalPathItemDto>.DatabaseRequestError(approvalItemsResult.ErrorMessage);

            // Execute entity deletion
            var deleteRequest = new DeleteEntitiesCommand<ApprovalPathItem>(DbContext,
                approvalItemsResult.Data?.FirstOrDefault());
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
                return Response<ApprovalPathItemDto>.DatabaseRequestError(deleteResult.ErrorMessage);

            var approvalPathItemsResponse = await GetApprovalPathItemsAsync(approvalPathId, new Request<ApprovalPathItemsCriteria>());
            if (approvalPathItemsResponse.Succeeded && !approvalPathItemsResponse.Data.IsNullOrEmpty())
            {
                var approvalPathItems = Mapper.Map<List<ApprovalPathItem>>(approvalPathItemsResponse.Data);
                UpdateSequenceNumber(approvalPathItems);

                var updateCommand = new UpdateEntitiesCommand<ApprovalPathItem>(
                    DbContext, approvalPathItems.ToArray());
                await updateCommand.ExecuteAsync();
            }

            var mappedResult = Mapper.Map<ApprovalPathItemDto>(approvalItemsResult.Data?.FirstOrDefault());
            return Response<ApprovalPathItemDto>.Success(mappedResult);
        }

        public async Task<Response<ApprovalPathItemDto>> DeactivateApprovalPathItemAsync(
            Guid approvalPathId,
            Guid approvalPathItemId)
        {
            var approvalItemCriteria = new ApprovalPathItemsCriteria()
            {
                ApprovalPathId = approvalPathId, SortByOrderNo = true
            };
            var dbRequest = new Request<ApprovalPathItemsCriteria>(approvalItemCriteria);
            var approvalItemsQuery = new GetApprovalPathItemsQuery(DbContext, dbRequest);
            var approvalItemsResult = await approvalItemsQuery.ExecuteQueryAsync();
            if (approvalItemsResult.Failed)
                return Response<ApprovalPathItemDto>.DatabaseRequestError(approvalItemsResult.ErrorMessage);
            if (approvalItemsResult.Data.IsNullOrEmpty())
                return Response<ApprovalPathItemDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, approvalPathId));

            var apprvalItems = approvalItemsResult.Data
                .AsEnumerable()
                .Select(item =>
                {
                    item.Approver = null;
                    item.IsActive = item.Id == approvalPathItemId ? false : item.IsActive;
                    return item;
                })
                .ToList();

            var deactivatedEntity = apprvalItems.FirstOrDefault(a => a.Id == approvalPathItemId);
            UpdateSequenceNumber(apprvalItems);

            var command = new UpdateEntitiesCommand<ApprovalPathItem>(
                DbContext, apprvalItems.ToArray());
            var commandResponse = await command.ExecuteAsync();
            if (commandResponse.Failed)
                return Response<ApprovalPathItemDto>.DatabaseRequestError(commandResponse.ErrorMessage);

            var deactivatedEntityDto = Mapper.Map<ApprovalPathItemDto>(deactivatedEntity);
            return Response< ApprovalPathItemDto>.Success(deactivatedEntityDto);
        }

        public async Task<Response<List<ApprovalPathDetailsDto>>> GetEntitiesByApproverAsync(
            Guid approverId)
        {
            var itemRequest = new Request<ApprovalPathItemsCriteria>(new ApprovalPathItemsCriteria()
            {
                ApproverId = approverId
            });
            var itemQuery = new GetApprovalPathItemsQuery(DbContext, itemRequest);
            var itemResponse = await itemQuery.ExecuteQueryAsync();
            if (itemResponse.Failed)
                return Response<List<ApprovalPathDetailsDto>>.DatabaseRequestError(itemResponse.ErrorMessage);
            if (itemResponse.Data.IsNullOrEmpty())
                return Response<List<ApprovalPathDetailsDto>>.Success(new List<ApprovalPathDetailsDto>());
            

            var approvalPathIds = itemResponse.Data.Select(item => item.ApprovalPathId).Distinct().ToList();
            var pathRequest = new Request<ApprovalPathsCriteria>(new ApprovalPathsCriteria()
            {
                Ids = approvalPathIds,
                IncludeApprovalPathItems = true
            });
            var pathQuery = new GetApprovalPathsQuery(DbContext, pathRequest);
            var pathResponse = await pathQuery.ExecuteQueryAsync();
            if (pathResponse.Failed)
                return Response<List<ApprovalPathDetailsDto>>.DatabaseRequestError(pathResponse.ErrorMessage);

            var entities = Mapper.Map<List<ApprovalPathDetailsDto>>(pathResponse.Data);
            return Response<List<ApprovalPathDetailsDto>>.Success(entities, pathResponse.TotalCount);
        }

        public async Task<Response<ApprovalPathDetailsDto>> CloneApprovalPathAsync(
            Guid id,
            ApprovalPathCloneDto payload)
        {
            var request = new Request<ApprovalPathsCriteria>(new ApprovalPathsCriteria()
            {
                Id = id,
                IncludeApprovalPathItems = true
            });
            var query = new GetApprovalPathsQuery(DbContext, request);
            var queryResponse = await query.ExecuteQueryAsync();
            if (queryResponse.Failed)
                return Response<ApprovalPathDetailsDto>.DatabaseRequestError(queryResponse.ErrorMessage);
            if (queryResponse.Data.IsNullOrEmpty())
                return Response<ApprovalPathDetailsDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, id));

            var createPayload = Mapper.Map<ApprovalPathCreateDto>(queryResponse.Data.FirstOrDefault());
            var entity = Mapper.Map<ApprovalPath>(createPayload);
            Mapper.Map(payload, entity);
            entity.ApprovalPathItems.ToList().ForEach(approvalPath => approvalPath.IsActive = true);
            UpdateSequenceNumber(entity.ApprovalPathItems);

            var command = new CreateEntitiesCommand<ApprovalPath>(DbContext, entity);
            var commandResponse = await command.ExecuteAsync();
            if (commandResponse.Failed)
                return Response<ApprovalPathDetailsDto>.DatabaseRequestError(commandResponse.ErrorMessage);

            return Response<ApprovalPathDetailsDto>.Success(
                Mapper.Map<ApprovalPathDetailsDto>(commandResponse.Data.FirstOrDefault()));
        }

        public async Task<Response<ApprovalPathDetailsDto>> GetApprovalPathByCodeAsync(EntityType entityType)
        {
            var request = new Request<ApprovalPathsCriteria>(new ApprovalPathsCriteria()
            {
                EntityType = entityType,
                UserId = UserContext.UserId,
                IncludeApprovalPathItems = true
            });
            var query = new GetApprovalPathsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
                return Response<ApprovalPathDetailsDto>.DatabaseRequestError(response.ErrorMessage);

            var entity = Mapper.Map<ApprovalPathDetailsDto>(response.Data.FirstOrDefault());
            return Response<ApprovalPathDetailsDto>.Success(entity);
        }

        private static void UpdateSequenceNumber(IEnumerable<ApprovalPathItem> approvalPathItems)
        {
            if (approvalPathItems.IsNullOrEmpty()) return;

            var sequenceNumber = 0;
            approvalPathItems = approvalPathItems
                .Where(approvalPathItem => approvalPathItem.IsActive)
                .Select(approvalPathItem =>
                {
                    approvalPathItem.ApprovalOrderNumber = ++sequenceNumber;
                    return approvalPathItem;
                }).ToList();
        }

        public async Task<Response<List<EntityModuleApprovalPathDto>>> GetEntityApprovalPathsAsync(
           Request<EntityModuleApprovalPathsCriteria> request)
        {
            var queryRequest = new GetEntityModuleApprovalPathsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<List<EntityModuleApprovalPathDto>>.DatabaseRequestError(
                    Resource.GetString(CoreResource.DatabaseIssue));

            var mappedEntities = Mapper.Map<List<EntityModuleApprovalPathDto>>(queryResult.Data);
            return Response<List<EntityModuleApprovalPathDto>>.Success(mappedEntities, queryResult.TotalCount);
        }

        public async Task<Response<EntityModuleApprovalPathDto>> CreateEntityApprovalPathsAsync(
            EntityModuleApprovalPathCreateDto createPayload)
        {
            var validationErrors = ValidateProperties(createPayload);
            if (!validationErrors.IsNullOrEmpty())
                return Response<EntityModuleApprovalPathDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));

            var commandEntity = Mapper.Map<EntityModuleApprovalPath>(createPayload);
            var commandRequest = new CreateEntitiesCommand<EntityModuleApprovalPath>(
                DbContext, commandEntity);
            var commandResult = await commandRequest.ExecuteAsync();
            if (commandResult.Failed)
                return Response<EntityModuleApprovalPathDto>.DatabaseRequestError(
                    Resource.GetString(CoreResource.CreateEntityError));

            var request = new Request<EntityModuleApprovalPathsCriteria>(new EntityModuleApprovalPathsCriteria()
            {
                Id = commandResult.Data.FirstOrDefault().Id
            });
            var queryRequest = new GetEntityModuleApprovalPathsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<EntityModuleApprovalPathDto>.DatabaseRequestError(
                    Resource.GetString(CoreResource.DatabaseIssue));

            var mappedEntity = Mapper.Map<EntityModuleApprovalPathDto>(queryResult.Data.FirstOrDefault());
            return Response<EntityModuleApprovalPathDto>.Success(mappedEntity);
        }

        public async Task<Response<EntityModuleApprovalPathDto>> UpdateEntityApprovalPathsAsync(Guid id, EntityModuleApprovalPathUpdateDto payload)
        {
            var validationErrors = ValidateProperties(payload);
            if (!validationErrors.IsNullOrEmpty())
                return Response<EntityModuleApprovalPathDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));

            var request = new Request<EntityModuleApprovalPathsCriteria>(new EntityModuleApprovalPathsCriteria()
            {
                Id = id
            });
            var query = new GetEntityModuleApprovalPathsQuery(DbContext, request);
            var queryResponse = await query.ExecuteQueryAsync();
            if (queryResponse.Failed)
                return Response<EntityModuleApprovalPathDto>.DatabaseRequestError(queryResponse.ErrorMessage);
            if (queryResponse.Data.IsNullOrEmpty())
                return Response<EntityModuleApprovalPathDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, id));

            var approvalPath = queryResponse.Data.FirstOrDefault();
            approvalPath.ApprovalPathId = payload.ApprovalPathId;
            approvalPath.ModuleId= payload.ModuleId;

            var command = new UpdateEntitiesCommand<EntityModuleApprovalPath>(DbContext, approvalPath);
            var commandResponse = await command.ExecuteAsync();
            if (commandResponse.Failed)
                return Response<EntityModuleApprovalPathDto>.DatabaseRequestError(queryResponse.ErrorMessage);

            var updatedItem = Mapper.Map<EntityModuleApprovalPathDto>(commandResponse.Data.FirstOrDefault());
            return Response<EntityModuleApprovalPathDto>.Success(updatedItem);
        }

        public async Task<Response<EntityModuleApprovalPathDto>> DeleteEntityApprovalPathsAsync(Guid id)
        {
            var request = new Request<EntityModuleApprovalPathsCriteria>(new EntityModuleApprovalPathsCriteria()
            {
                Id = id
            });
            var queryRequest = new GetEntityModuleApprovalPathsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<EntityModuleApprovalPathDto>.DatabaseRequestError(
                    Resource.GetString(CoreResource.DatabaseIssue));

            var deleteRequest = new DeleteEntitiesCommand<EntityModuleApprovalPath>(DbContext,
                queryResult.Data?.FirstOrDefault());
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
                return Response<EntityModuleApprovalPathDto>.DatabaseRequestError(
                    Resource.GetString(CoreResource.DeleteEntityError, id));

            var mappedEntity = Mapper.Map<EntityModuleApprovalPathDto>(queryResult.Data?.FirstOrDefault());
            return Response<EntityModuleApprovalPathDto>.Success(mappedEntity);
        }
    }
}

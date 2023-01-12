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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Administration.Domain
{
    public class ApprovalPathService :
        EntityServiceBase<AdministrationDbContext>, IApprovalPathService
    {
        private readonly IEntityModuleApprovalPathListQuery _entityModuleApprovalPathListQuery;
        private readonly IEntityModuleApprovalPathSaveCommand _entityModuleApprovalPathSaveCommand;
        private readonly IEntityModuleApprovalPathDeleteCommand _entityModuleApprovalPathDeleteCommand;

        private readonly IApprovalPathListQuery _approvalPathListQuery;
        private readonly IApprovalPathCreateCommand _createCommand;
        private readonly IApprovalPathUpdateCommand _updateCommand;
        private readonly IApprovalPathDeleteCommand _deleteCommand;
        private readonly IApprovalPathCloneCommand _cloneCommand;

        private readonly IApprovalPathItemListQuery _approvalPathItemListQuery;
        private readonly IApprovalPathItemCreateCommand _itemCreateCommand;
        private readonly IApprovalPathItemUpdateCommand _itemUpdateCommand;
        private readonly IApprovalPathItemDeleteCommand _itemDeleteCommand;

        public ApprovalPathService(
            AdministrationDbContext context,
            ILogger<ApprovalPathService> logger,
            IMapper mapper,

            IEntityModuleApprovalPathListQuery entityModuleApprovalPathListQuery,
            IEntityModuleApprovalPathSaveCommand entityModuleApprovalPathSaveCommand,
            IEntityModuleApprovalPathDeleteCommand entityModuleApprovalPathDeleteCommand,
            IApprovalPathListQuery approvalPathListQuery,
            IApprovalPathItemListQuery approvalPathItemListQuery,
            IApprovalPathCreateCommand createCommand,
            IApprovalPathUpdateCommand updateCommand,
            IApprovalPathDeleteCommand deleteCommand,
            IApprovalPathCloneCommand cloneCommand,
            IApprovalPathItemCreateCommand itemCreateCommand,
            IApprovalPathItemUpdateCommand itemUpdateCommand,
            IApprovalPathItemDeleteCommand itemDeleteCommand)
            : base(context, context.UserContext, mapper, logger)
        {
            _entityModuleApprovalPathListQuery = entityModuleApprovalPathListQuery;
            _entityModuleApprovalPathSaveCommand = entityModuleApprovalPathSaveCommand;
            _entityModuleApprovalPathDeleteCommand = entityModuleApprovalPathDeleteCommand;
            _approvalPathListQuery = approvalPathListQuery;
            _approvalPathItemListQuery = approvalPathItemListQuery;
            _createCommand = createCommand;
            _updateCommand = updateCommand;
            _deleteCommand = deleteCommand;
            _cloneCommand = cloneCommand;
            _itemCreateCommand = itemCreateCommand;
            _itemUpdateCommand = itemUpdateCommand;
            _itemDeleteCommand = itemDeleteCommand;
        }

        public async Task<Response<ApprovalPathDetailsDto>> GetApprovalPathAsync(Guid id)
        {
            try
            {
                var approvalPathResult = await Task.Run(() => _approvalPathListQuery
                    .GetQuery(new ApprovalPathListCriteria { Id = id })
                    .FirstOrDefault());
                return Response<ApprovalPathDetailsDto>.Success(approvalPathResult);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<ApprovalPathDetailsDto>.BadRequestError(
                    $"Error while retrieving apprroval path with id: {id} ");
            }
        }

        public async Task<Response<List<ApprovalPathDto>>> GetApprovalPathsAsync(
            ApprovalPathsCriteriaDto criteria)
        {

            try
            {
                var listCriteria = Mapper.Map<ApprovalPathListCriteria>(criteria);
                var approvalPathResult = await Task.Run(() => _approvalPathListQuery
                    .GetQuery<ApprovalPathDto>(listCriteria, entity => entity)
                    .Cast<ApprovalPathDto>()
                    .ToList());
                var totalCount = _approvalPathListQuery.GetTotalCount();
                return Response<List<ApprovalPathDto>>.Success(approvalPathResult, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ApprovalPathDto>>.BadRequestError(
                    $"Error while retrieving apprroval paths.");
            }
        }

        public async Task<Response<ApprovalPathDetailsDto>> CreateApprovalPathAsync(
            ApprovalPathCreateDto createPayload)
        {
            try
            {
                var validationErrors = ValidateProperties(createPayload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<ApprovalPathDetailsDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<ApprovalPathCreateCommandModel>(createPayload);
                await _createCommand.ExecuteAsync(commandModel);

                var entityResult = _createCommand.GetResult();
                return await GetApprovalPathAsync(entityResult.Id);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<ApprovalPathDetailsDto>.BadRequestError(
                    $"Error while creating approval path.");
            }
        }

        public async Task<Response<ApprovalPathDetailsDto>> UpdateApprovalPathAsync(
            Guid id, ApprovalPathUpdateDto updateEntity)
        {
            try
            {
                var validationErrors = ValidateProperties(updateEntity);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<ApprovalPathDetailsDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<ApprovalPathUpdateCommandModel>(updateEntity);
                commandModel.ApprovalPathId = id;
                await _updateCommand.ExecuteAsync(commandModel);

                var entityResult = _updateCommand.GetResult();
                return await GetApprovalPathAsync(entityResult.Id);
            }
            catch(Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<ApprovalPathDetailsDto>.BadRequestError(
                    $"Error while updating approval path: {id}.");
            }
        }

        public async Task<Response<bool>> DeleteApprovalPathAsync(Guid id)
        {
            try
            {
                await _deleteCommand.ExecuteAsync(new ApprovalPathDeleteCommandModel { ApprovalPathId = id });

                var entityResult = _deleteCommand.GetResult();
                return Response<bool>.Success(true);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<bool>.BadRequestError(
                    $"Error while deleting approval path with id: {id}.");
            }
        }

        public async Task<Response<List<ApprovalPathItemDto>>> GetApprovalPathItemsAsync(
            Guid approvalPathId,
            ApprovalPathItemsCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<ApprovalPathItemListCriteria>(criteria);
                listCriteria.ApprovalPathId = approvalPathId;
                var approvalItemsResult = await _approvalPathItemListQuery
                    .GetQuery(listCriteria)
                    .ToListAsync();
                var totalCount = _approvalPathItemListQuery.GetTotalCount();

                return Response<List<ApprovalPathItemDto>>.Success(approvalItemsResult, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ApprovalPathItemDto>>.BadRequestError(
                    $"Error while retrieving approval path items with approval path id: {approvalPathId}.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateApprovalPathItemAsync(
            Guid approvalPathId,
            ApprovalPathItemCreateDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<ApprovalPathItemCreateCommandModel>(payload);
                commandModel.ApprovalPathId = approvalPathId;

                await _itemCreateCommand.ExecuteAsync(commandModel);

                var entityResult = _itemCreateCommand.GetResult();
                //var response = await GetApprovalPathItemsAsync(id, new ApprovalPathItemsCriteriaDto { Id = entityResult.Id});
                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating approval path item with approval path  id: {approvalPathId}.");
            }
        }

        public async Task<Response<ApprovalPathItemDto>> UpdateApprovalPathItemAsync(
            Guid id,
            Guid itemId,
            ApprovalPathItemUpdateDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<ApprovalPathItemDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                // Execute update entity
                var commandModel = Mapper.Map<ApprovalPathItemUpdateCommandModel>(payload);
                commandModel.ApprovalPathId = id;
                commandModel.ApprovalPathItemId = itemId;

                await _itemUpdateCommand.ExecuteAsync(commandModel);

                var entityResult = _itemUpdateCommand.GetResult();
                var response = await GetApprovalPathItemsAsync(id, new ApprovalPathItemsCriteriaDto { Id = entityResult.Id});

                return Response<ApprovalPathItemDto>.Success(response.Data.FirstOrDefault());
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<ApprovalPathItemDto>.BadRequestError(
                    $"Error while updating approval path item with item id: {itemId}.");
            }
        }

        public async Task<Response<bool>> DeleteApprovalPathItemAsync(
            Guid approvalPathId,
            Guid approvalPathItemId)
        {
            try
            {
                await _itemDeleteCommand.ExecuteAsync(
                    new ApprovalPathItemDeleteCommandModel 
                    {
                        ApprovalPathItemId = approvalPathItemId,
                        ApprovalPathId = approvalPathId,
                    });
                var entityResult = _itemDeleteCommand.GetResult();

                return Response<bool>.Success(true);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<bool>.BadRequestError(
                    $"Error while deleting approval path item with id: {approvalPathId}.");
            }
        }

        public async Task<Response<List<ApprovalPathDetailsDto>>> GetEntitiesByApproverAsync(
            Guid approverId)
        {

            try
            {
                var approvalPathItemsResult = await Task.Run(() => _approvalPathItemListQuery
                    .GetQuery(new ApprovalPathItemListCriteria { ApproverId = approverId })
                    .ToList());
                if (approvalPathItemsResult.IsNullOrEmpty())
                    return Response<List<ApprovalPathDetailsDto>>.Success(new List<ApprovalPathDetailsDto>());

                var approvalPathIds = approvalPathItemsResult
                    .Select(item => item.ApprovalPathId)
                    .Distinct()
                    .ToList();

                var approvalPathsResult = await Task.Run(() => _approvalPathListQuery
                    .GetQuery(new ApprovalPathListCriteria { Ids = approvalPathIds })
                    .ToList());
                var totalCount = _approvalPathListQuery.GetTotalCount();

                return Response<List<ApprovalPathDetailsDto>>.Success(approvalPathsResult, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ApprovalPathDetailsDto>>.BadRequestError(
                    $"Error while retrieving approval paths by approver with id {approverId}.");
            }
        }

        public async Task<Response<ApprovalPathDetailsDto>> CloneApprovalPathAsync(
            Guid id,
            ApprovalPathCloneDto payload)
        {
            try
            {
                var commandModel = Mapper.Map<ApprovalPathCloneCommandModel>(payload);
                commandModel.ApprovalPathId = id;
                await _cloneCommand.ExecuteAsync(commandModel);

                var entityResult = _cloneCommand.GetResult();

                return await GetApprovalPathAsync(entityResult.Id);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<ApprovalPathDetailsDto>.BadRequestError(
                    $"Error while cloning approval path with id: {id}.");
            }
        }

        public async Task<Response<ApprovalPathDetailsDto>> GetApprovalPathByCodeAsync(EntityType entityType)
        {
            try
            {
                var approvalPathResult = await Task.Run(() => _approvalPathListQuery
                    .GetQuery(new ApprovalPathListCriteria
                    {
                        EntityType = entityType,
                        UserId = UserContext.UserId
                    }).FirstOrDefault());

                return Response<ApprovalPathDetailsDto>.Success(approvalPathResult);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<ApprovalPathDetailsDto>.BadRequestError(
                    $"Error while retrieving approval paths details by EntityType : {Enum.GetName(entityType)}.");
            }
        }

        public async Task<Response<List<EntityModuleApprovalPathDto>>> GetEntityApprovalPathsAsync(
           EntityModuleApprovalPathsCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<EntityModuleApprovalPathListCriteria>(criteria);
                var entityModules = await Task.Run(() => _entityModuleApprovalPathListQuery.GetQuery(listCriteria).ToList());
                var totalCount = _entityModuleApprovalPathListQuery.GetTotalCount();

                return Response<List<EntityModuleApprovalPathDto>>.Success(entityModules, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<EntityModuleApprovalPathDto>>.BadRequestError(
                    $"Error while retrieving entity module approval paths.");
            }
        }

        public async Task<Response<IdResponseDto>> AssignEntityApprovalPathsAsync(
            EntityModuleApprovalPathSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<EntityModuleApprovalPathSaveCommandModel>(payload);
                await _entityModuleApprovalPathSaveCommand.ExecuteAsync(commandModel);
                var entityResult = _entityModuleApprovalPathSaveCommand.GetResult();

                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (DatabaseAccessException ex)
            {
                Logger.LogError(ex.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(ex.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating assigning module approval path.");
            }
        }

        public async Task<Response<bool>> DeleteEntityApprovalPathsAsync(Guid id)
        {
            try
            {
                var commandModel = new EntityModuleApprovalPathDeleteCommandModel() { EntityModuleApprovalPathId = id };
                await _entityModuleApprovalPathDeleteCommand.ExecuteAsync(commandModel);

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
                    $"Error while deleting entity module approval path with id: {id}.");
            }
        }
    }
}

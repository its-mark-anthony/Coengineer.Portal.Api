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

namespace Coengineer.Portal.Administration
{
    public class ApprovalPathService :
        EntityServiceBase<AdministrationDbContext>, IApprovalPathService
    {
        public ApprovalPathService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper) { }

        public async Task<Response<ApprovalPathDetailsDto>> GetEntityAsync(Guid id)
        {
            var criteria = new ApprovalPathsCriteria()
            {
                Id = id,
                IncludeApprovalPathItems = true,
                SortApprovalItems = true
            };
            var request = new Request<ApprovalPathsCriteria>(criteria);
            var query = new GetApprovalPathsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<ApprovalPathDetailsDto>.BadRequestError(error);
            }

            var mappedResult = Mapper.Map<ApprovalPathDetailsDto>(response.Data.FirstOrDefault());
            return Response<ApprovalPathDetailsDto>.Success(mappedResult);
        }

        public async Task<Response<List<ApprovalPathDto>>> GetEntitiesAsync(
            Request<ApprovalPathsCriteria> request)
        {
            var query = new GetApprovalPathsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<List<ApprovalPathDto>>.BadRequestError(error);
            }

            var mappedEntities = Mapper.Map<List<ApprovalPathDto>>(response.Data);
            return Response<List<ApprovalPathDto>>.Success(mappedEntities, response.TotalCount);
        }

        public async Task<Response<ApprovalPathDetailsDto>> CreateEntityAsync(
            ApprovalPathCreateDto createEntity)
        {
            var approvalPath = Mapper.Map<ApprovalPathCreateDto, ApprovalPath>(createEntity);
            UpdateSequenceNumber(approvalPath.ApprovalPathItems);

            var approvalPathCreate = new CreateEntitiesCommand<ApprovalPath>(DbContext, approvalPath);
            var approvalPathResult = await approvalPathCreate.ExecuteAsync();
            if (approvalPathResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approvalPathResult.ErrorMessage
                };
                return Response<ApprovalPathDetailsDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<ApprovalPathDetailsDto>(approvalPathResult.Data.FirstOrDefault());
            return Response<ApprovalPathDetailsDto>.Success(mappedEntity);
        }

        public async Task<Response<ApprovalPathDetailsDto>> UpdateEntityAsync(
            Guid id, ApprovalPathUpdateDto updateEntity)
        {
            var approvalItemCriteria = new ApprovalPathItemsCriteria() { ApprovalPathId = id };
            var dbRequest = new Request<ApprovalPathItemsCriteria>(approvalItemCriteria);

            var approvalItemsQuery = new GetApprovalPathItemsQuery(DbContext, dbRequest);
            var approvalItemsResult = await approvalItemsQuery.ExecuteQueryAsync();
            if (approvalItemsResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approvalItemsResult.ErrorMessage
                };
                return Response<ApprovalPathDetailsDto>.BadRequestError(error);
            }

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
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<ApprovalPathDetailsDto>.BadRequestError(error);
            }
            if (queryResult.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.EntityNotFound, id)
                };
                return Response<ApprovalPathDetailsDto>.UnprocessableEntityError(error);
            }

            var approvalPath = Mapper.Map(updateEntity, queryResult.Data.FirstOrDefault());
            UpdateSequenceNumber(approvalPath.ApprovalPathItems);

            var approvalPathUpdate = new UpdateEntitiesCommand<ApprovalPath>(DbContext, approvalPath);
            var approvalPathResult = await approvalPathUpdate.ExecuteAsync();
            if (approvalPathResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approvalPathResult.ErrorMessage
                };
                return Response<ApprovalPathDetailsDto>.BadRequestError(error);
            }

            var mappedResult = Mapper.Map<ApprovalPathDetailsDto>(approvalPathResult.Data.FirstOrDefault());
            return Response<ApprovalPathDetailsDto>.Success(mappedResult);
        }

        public async Task<Response<ApprovalPathDetailsDto>> DeleteEntityAsync(Guid entityId)
        {
            var request = new Request<ApprovalPathsCriteria>(new ApprovalPathsCriteria() { Id = entityId });
            var query = new GetApprovalPathsQuery(DbContext, request);
            var getResponse = await query.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                };
                return Response<ApprovalPathDetailsDto>.BadRequestError(error);
            }
            if (getResponse.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.EntityNotFound, entityId)
                };
                return Response<ApprovalPathDetailsDto>.UnprocessableEntityError(error);
            }

            // Execute deletion
            var command = new DeleteEntitiesCommand<ApprovalPath>(DbContext, getResponse.Data.FirstOrDefault());
            var deleteResponse = await command.ExecuteAsync();
            if (deleteResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = deleteResponse.ErrorMessage
                };
                return Response<ApprovalPathDetailsDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<ApprovalPathDetailsDto>(getResponse.Data.FirstOrDefault());
            return Response<ApprovalPathDetailsDto>.Success(mappedEntity);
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
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approvalItemsResult.ErrorMessage
                };
                return Response<List<ApprovalPathItemDto>>.BadRequestError(error);
            }

            var mappedResult = Mapper.Map<IEnumerable<ApprovalPathItemDto>>(approvalItemsResult.Data);
            return Response<List<ApprovalPathItemDto>>.Success(mappedResult.ToList(), approvalItemsResult.TotalCount);
        }

        public async Task<Response<ApprovalPathItemDto>> CreateApprovalPathItemAsync(
            Guid approvalPathId,
            ApprovalPathItemCreateDto payload)
        {
            var sequenceNumber = 0;
            var approvalPathResponse = await GetEntityAsync(approvalPathId);
            if (approvalPathResponse.Succeeded && approvalPathResponse.Data != null)
            {
                sequenceNumber = approvalPathResponse.Data.ApprovalPathItems
                    .Select(item => item.ApprovalOrderNumber)
                    .DefaultIfEmpty(0)
                    .Max() + 1;
            }

            var approvalPathItem = Mapper.Map<ApprovalPathItem>(payload);
            if (Equals(approvalPathItem, null))
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.EntityNotFound)
                };
                return Response<ApprovalPathItemDto>.BadRequestError(error);
            }
            approvalPathItem.ApprovalOrderNumber = sequenceNumber;
            approvalPathItem.ApprovalPathId = approvalPathId;

            var approvalPathItemCreate = new CreateEntitiesCommand<ApprovalPathItem>(DbContext, approvalPathItem);
            var approvalPathItemResult = await approvalPathItemCreate.ExecuteAsync();
            if (approvalPathItemResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approvalPathItemResult.ErrorMessage
                };
                return Response<ApprovalPathItemDto>.BadRequestError(error);
            }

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
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResponse.ErrorMessage
                };
                return Response<ApprovalPathItemDto>.BadRequestError(error);
            }
            if (queryResponse.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.EntityNotFound, id)
                };
                return Response<ApprovalPathItemDto>.UnprocessableEntityError(error);
            }

            var approvalPath = queryResponse.Data.FirstOrDefault();
            var approvalPathItem = approvalPath.ApprovalPathItems
                .FirstOrDefault(item => item.Status == ActivationStatus.Active && item.Id == itemId);
            if (approvalPathItem == null)
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.EntityNotFound, itemId)
                };
                return Response<ApprovalPathItemDto>.UnprocessableEntityError(error);
            }

            approvalPathItem.Approver = null;
            Mapper.Map(payload, approvalPathItem);

            var command = new UpdateEntitiesCommand<ApprovalPathItem>(DbContext, approvalPathItem);
            var commandResponse = await command.ExecuteAsync();
            if (commandResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResponse.ErrorMessage
                };
                return Response<ApprovalPathItemDto>.BadRequestError(error);
            }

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
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approvalItemsResult.ErrorMessage
                };
                return Response<ApprovalPathItemDto>.BadRequestError(error);
            }

            // Execute entity deletion
            var deleteRequest = new DeleteEntitiesCommand<ApprovalPathItem>(DbContext,
                approvalItemsResult.Data?.FirstOrDefault());
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = deleteResult.ErrorMessage
                };
                return Response<ApprovalPathItemDto>.BadRequestError(error);
            }

            var approvalPathItemsResponse = await GetApprovalPathItemsAsync(approvalPathId, new Request<ApprovalPathItemsCriteria>());
            if (approvalPathItemsResponse.Succeeded && !approvalPathItemsResponse.Data.IsNullOrEmpty())
            {
                var approvalPathItems = Mapper.Map<List<ApprovalPathItem>>(approvalPathItemsResponse.Data);
                UpdateSequenceNumber(approvalPathItems);

                var updateCommand = new UpdateEntitiesCommand<ApprovalPathItem>(DbContext, approvalPathItems.ToArray());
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
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approvalItemsResult.ErrorMessage
                };
                return Response<ApprovalPathItemDto>.BadRequestError(error);
            }
            if (approvalItemsResult.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.EntityNotFound, approvalPathId)
                };
                return Response<ApprovalPathItemDto>.UnprocessableEntityError(error);
            }

            var apprvalItems = approvalItemsResult.Data
                .AsEnumerable()
                .Select(item =>
                {
                    item.Approver = null;
                    item.Status = item.Id == approvalPathItemId ? ActivationStatus.Inactive : item.Status;
                    return item;
                })
                .ToList();

            var deactivatedEntity = apprvalItems.FirstOrDefault(a => a.Id == approvalPathItemId);
            UpdateSequenceNumber(apprvalItems);

            var command = new UpdateEntitiesCommand<ApprovalPathItem>(DbContext, apprvalItems.ToArray());
            var commandResponse = await command.ExecuteAsync();
            if (commandResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = commandResponse.ErrorMessage
                };
                return Response<ApprovalPathItemDto>.BadRequestError(error);
            }

            var deactivatedEntityDto = Mapper.Map<ApprovalPathItemDto>(deactivatedEntity);
            return Response< ApprovalPathItemDto>.Success(deactivatedEntityDto);
        }

        public async Task<Response<List<ApprovalPathSummaryDto>>> GetSummaryByModuleAsync(Guid moduleId)
        {
            var loggedUserId = UserContext.GetInstance().UserId;
            var pathRequest = new Request<ApprovalPathsCriteria>(new ApprovalPathsCriteria()
            {
                IncludeApprovalPathItems = true,
                UserId = loggedUserId
            });
            var pathQuery = new GetApprovalPathsQuery(DbContext, pathRequest);
            var pathResponse = await pathQuery.ExecuteQueryAsync();
            if (pathResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = pathResponse.ErrorMessage
                };
                return Response<List<ApprovalPathSummaryDto>>.BadRequestError(error);
            }
            if (pathResponse.Data.IsNullOrEmpty())
            {
                return Response<List<ApprovalPathSummaryDto>>.Success(new List<ApprovalPathSummaryDto>());
            }

            var approvalPathIds = pathResponse.Data.Select(path => path.Id).Distinct();
            var userPathRequest = new Request<UserModuleApprovalPathsCriteria>(new UserModuleApprovalPathsCriteria()
            {
                ModuleId = moduleId,
                ApprovalPathIds = approvalPathIds,
                IncludeApprovalPath = true,
                IncludeUser = true
            });
            var userPathQuery = new GetUserModuleApprovalPathsQuery(DbContext, userPathRequest);
            var userPathResponse = await userPathQuery.ExecuteQueryAsync();
            if (userPathResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = userPathResponse.ErrorMessage
                };
                return Response<List<ApprovalPathSummaryDto>>.BadRequestError(error);
            }
            if (userPathResponse.Data.IsNullOrEmpty())
            {
                return Response<List<ApprovalPathSummaryDto>>.Success(new List<ApprovalPathSummaryDto>());
            }

            var pathDtos = Mapper.Map<List<ApprovalPathDetailsDto>>(pathResponse.Data);
            var userPathDtos = Mapper.Map<List<UserModuleApprovalPathDto>>(userPathResponse.Data);
            var summaryList = pathDtos
                .Select(path => {
                    var item = path.ApprovalPathItems.FirstOrDefault(item => item.Approver.UserId == loggedUserId);
                    var userPaths = userPathDtos.Where(userPath => userPath.ApprovalPath.Id == path.Id);

                    var summary = new ApprovalPathSummaryDto()
                    {
                        ApprovalOrderNumber = item.ApprovalOrderNumber,
                        ApprovalPaths = path.ApprovalPathItems,
                        UserIds = userPaths.Select(userPath => userPath.User.Id)
                    };

                    return summary; 
                })
                .Where(summary => !summary.UserIds.IsNullOrEmpty())
                .ToList();

            return Response<List<ApprovalPathSummaryDto>>.Success(summaryList, summaryList.Count());
        }

        public async Task<Response<ApprovalPathDetailsDto>> GetUserApprovalPathAsync(
            Guid userId,
            Guid moduleId)
        {
            var userApprovalRequest = new Request<UserModuleApprovalPathsCriteria>(
                new UserModuleApprovalPathsCriteria()
                {
                    ModuleId = moduleId,
                    UserId = userId
                });
            var userApprovalQuery = new GetUserModuleApprovalPathsQuery(DbContext, userApprovalRequest);
            var userApprovalResponse = await userApprovalQuery.ExecuteQueryAsync();
            if (userApprovalResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = userApprovalResponse.ErrorMessage
                };
                return Response<ApprovalPathDetailsDto>.BadRequestError(error);
            }
            if (userApprovalResponse.Data.IsNullOrEmpty())
                return Response<ApprovalPathDetailsDto>.Success(null);

            var approvalPathRequest = new Request<ApprovalPathsCriteria>(new ApprovalPathsCriteria()
            {
                Id = userApprovalResponse.Data.FirstOrDefault().ApprovalPathId,
                IncludeApprovalPathItems = true
            });
            var approvalPathQuery = new GetApprovalPathsQuery(DbContext, approvalPathRequest);
            var approvalPathResponse = await approvalPathQuery.ExecuteQueryAsync();
            if (approvalPathResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approvalPathResponse.ErrorMessage
                };
                return Response<ApprovalPathDetailsDto>.BadRequestError(error);
            }

            var mappedResult = Mapper.Map<ApprovalPathDetailsDto>(approvalPathResponse.Data.FirstOrDefault());
            return Response<ApprovalPathDetailsDto>.Success(mappedResult);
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
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = itemResponse.ErrorMessage
                };
                return Response<List<ApprovalPathDetailsDto>>.BadRequestError(error);
            }
            if (itemResponse.Data.IsNullOrEmpty())
            {
                return Response<List<ApprovalPathDetailsDto>>.Success(new List<ApprovalPathDetailsDto>());
            }

            var approvalPathIds = itemResponse.Data.Select(item => item.ApprovalPathId).Distinct().ToList();
            var pathRequest = new Request<ApprovalPathsCriteria>(new ApprovalPathsCriteria()
            {
                Ids = approvalPathIds,
                IncludeApprovalPathItems = true
            });
            var pathQuery = new GetApprovalPathsQuery(DbContext, pathRequest);
            var pathResponse = await pathQuery.ExecuteQueryAsync();
            if (pathResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = pathResponse.ErrorMessage
                };
                return Response<List<ApprovalPathDetailsDto>>.BadRequestError(error);
            }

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
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResponse.ErrorMessage
                };
                return Response<ApprovalPathDetailsDto>.BadRequestError(error);
            }
            if (queryResponse.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.EntityNotFound, id)
                };
                return Response<ApprovalPathDetailsDto>.UnprocessableEntityError(error);
            }

            var createPayload = Mapper.Map<ApprovalPathCreateDto>(queryResponse.Data.FirstOrDefault());
            var entity = Mapper.Map<ApprovalPath>(createPayload);
            Mapper.Map(payload, entity);
            UpdateSequenceNumber(entity.ApprovalPathItems);

            var command = new CreateEntitiesCommand<ApprovalPath>(DbContext, entity);
            var commandResponse = await command.ExecuteAsync();
            if (commandResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = commandResponse.ErrorMessage
                };
                return Response<ApprovalPathDetailsDto>.BadRequestError(error);
            }

            return Response<ApprovalPathDetailsDto>.Success(
                Mapper.Map<ApprovalPathDetailsDto>(commandResponse.Data.FirstOrDefault()));
        }

        private void UpdateSequenceNumber(IEnumerable<ApprovalPathItem> approvalPathItems)
        {
            if (approvalPathItems.IsNullOrEmpty()) return;

            var sequenceNumber = 0;
            approvalPathItems = approvalPathItems
                .Where(approvalPathItem => approvalPathItem.Status == ActivationStatus.Active)
                .Select(approvalPathItem =>
                {
                    approvalPathItem.ApprovalOrderNumber = ++sequenceNumber;
                    return approvalPathItem;
                }).ToList();
        }
    }
}

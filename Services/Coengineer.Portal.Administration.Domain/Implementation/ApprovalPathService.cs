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

        public async Task<ServiceEntityResponse<ApprovalPathDetailsDto>> GetEntityAsync(Guid id)
        {
            var criteria = new ApprovalPathsCriteria()
            {
                Id = id,
                IncludeApprovalPathItems = true,
                SortApprovalItems = true
            };
            var request = new DbRequest<ApprovalPathsCriteria>(criteria);
            var query = new GetApprovalPathsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return ResponseEntityError<ApprovalPathDetailsDto>(error);
            }

            var mappedResult = Mapper.Map<ApprovalPathDetailsDto>(
                response.Result.FirstOrDefault());
            return ResponseEntity(mappedResult);
        }

        public async Task<ServiceCollectionResponse<ApprovalPathDto>> GetEntitiesAsync(DbRequest<ApprovalPathsCriteria> request)
        {
            var query = new GetApprovalPathsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return ResponseCollectionError<ApprovalPathDto>(error);
            }

            var mappedEntities = Mapper.Map<List<ApprovalPathDto>>(response.Result);
            return ResponseCollection(mappedEntities, response.TotalCount);
        }

        public async Task<ServiceEntityResponse<ApprovalPathDetailsDto>> CreateEntityAsync(
            ApprovalPathCreateDto createEntity)
        {
            var approvalPath = Mapper.Map<ApprovalPathCreateDto, ApprovalPath>(createEntity);
            UpdateSequenceNumber(approvalPath.ApprovalPathItems);

            var approvalPathCreate = new CreateEntitiesCommand<ApprovalPath>(DbContext, approvalPath);
            var approvalPathResult = await approvalPathCreate.ExecuteAsync();
            if (approvalPathResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approvalPathResult.ErrorMessage
                };
                return ResponseEntityError<ApprovalPathDetailsDto>(error);
            }

            return ResponseEntity(Mapper.Map<ApprovalPathDetailsDto>(approvalPathResult.Result.FirstOrDefault()));
        }

        public async Task<ServiceEntityResponse<ApprovalPathDetailsDto>> UpdateEntityAsync(
            Guid id, ApprovalPathUpdateDto updateEntity)
        {
            var approvalItemCriteria = new ApprovalPathItemsCriteria() { ApprovalPathId = id };
            var dbRequest = new DbRequest<ApprovalPathItemsCriteria>(approvalItemCriteria);

            var approvalItemsQuery = new GetApprovalPathItemsQuery(DbContext, dbRequest);
            var approvalItemsResult = await approvalItemsQuery.ExecuteQueryAsync();
            if (approvalItemsResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approvalItemsResult.ErrorMessage
                };
                return ResponseEntityError<ApprovalPathDetailsDto>(error);
            }

            if (!approvalItemsResult.Result.IsNullOrEmpty())
            {
                var approvalItemsDeleteQuery = new DeleteEntitiesCommand<ApprovalPathItem>(
                    DbContext, approvalItemsResult.Result.ToArray());
                await approvalItemsDeleteQuery.ExecuteAsync();
            }

            // Update the corresponding approval-path together with its approval-items
            var request = new DbRequest<ApprovalPathsCriteria>(new ApprovalPathsCriteria() { Id = id });
            var queryRequest = new GetApprovalPathsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return ResponseEntityError<ApprovalPathDetailsDto>(error);
            }
            if (queryResult.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<ApprovalPathDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            var approvalPath = Mapper.Map(updateEntity, queryResult.Result.FirstOrDefault());
            UpdateSequenceNumber(approvalPath.ApprovalPathItems);

            var approvalPathUpdate = new UpdateEntitiesCommand<ApprovalPath>(DbContext, approvalPath);
            var approvalPathResult = await approvalPathUpdate.ExecuteAsync();
            if (approvalPathResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approvalPathResult.ErrorMessage
                };
                return ResponseEntityError<ApprovalPathDetailsDto>(error);
            }

            var mappedResult = Mapper.Map<ApprovalPathDetailsDto>(approvalPathResult.Result.FirstOrDefault());
            return ResponseEntity(mappedResult);
        }

        public async Task<ServiceEntityResponse<ApprovalPathDetailsDto>> DeleteEntityAsync(Guid entityId)
        {
            var request = new DbRequest<ApprovalPathsCriteria>(new ApprovalPathsCriteria() { Id = entityId });
            var query = new GetEntitiesQuery<ApprovalPath, ApprovalPathsCriteria>(DbContext, request);
            var getResponse = await query.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                };
                return ResponseEntityError<ApprovalPathDetailsDto>(error);
            }
            if (getResponse.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<ApprovalPathDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, entityId));
            }

            // Execute deletion
            var command = new DeleteEntitiesCommand<ApprovalPath>(DbContext, getResponse.Result.FirstOrDefault());
            var deleteResponse = await command.ExecuteAsync();
            if (deleteResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = deleteResponse.ErrorMessage
                };
                return ResponseEntityError<ApprovalPathDetailsDto>(error);
            }

            var mappedEntity = Mapper.Map<ApprovalPathDetailsDto>(getResponse.Result.FirstOrDefault());
            return ResponseEntity(mappedEntity);
        }

        public async Task<ServiceCollectionResponse<ApprovalPathItemDto>> GetApprovalPathItemsAsync(
            Guid approvalPathId,
            DbRequest<ApprovalPathItemsCriteria> request)
        {
            request.Criteria.ApprovalPathId = approvalPathId;
            request.Criteria.SortByOrderNo = true;

            var approvalItemsQuery = new GetApprovalPathItemsQuery(DbContext, request);
            var approvalItemsResult = await approvalItemsQuery.ExecuteQueryAsync();
            if (approvalItemsResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approvalItemsResult.ErrorMessage
                };
                return ResponseCollectionError<ApprovalPathItemDto>(error);
            }

            var mappedResult = Mapper.Map<IEnumerable<ApprovalPathItemDto>>(approvalItemsResult.Result);
            return ResponseCollection(mappedResult.ToList(), approvalItemsResult.TotalCount);
        }

        public async Task<ServiceEntityResponse<ApprovalPathItemDto>> CreateApprovalPathItemAsync(
            Guid approvalPathId,
            ApprovalPathItemCreateDto payload)
        {
            var sequenceNumber = 0;
            var approvalPathResponse = await GetEntityAsync(approvalPathId);
            if (approvalPathResponse.IsSuccessful && approvalPathResponse.Data != null)
            {
                sequenceNumber = approvalPathResponse.Data.ApprovalPathItems
                    .Select(item => item.ApprovalOrderNumber)
                    .DefaultIfEmpty(0)
                    .Max() + 1;
            }

            var approvalPathItem = Mapper.Map<ApprovalPathItem>(payload);
            if (Equals(approvalPathItem, null))
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.EntityNotFound)
                };
                return ResponseEntityError<ApprovalPathItemDto>(error);
            }
            approvalPathItem.ApprovalOrderNumber = sequenceNumber;
            approvalPathItem.ApprovalPathId = approvalPathId;

            var approvalPathItemCreate = new CreateEntitiesCommand<ApprovalPathItem>(DbContext, approvalPathItem);
            var approvalPathItemResult = await approvalPathItemCreate.ExecuteAsync();
            if (approvalPathItemResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approvalPathItemResult.ErrorMessage
                };
                return ResponseEntityError<ApprovalPathItemDto>(error);
            }

            var mappedResult = Mapper.Map<ApprovalPathItemDto>(
                approvalPathItemResult.Result.FirstOrDefault());
            return ResponseEntity(mappedResult);
        }

        public async Task<ServiceEntityResponse<ApprovalPathItemDto>> UpdateApprovalPathItemAsync(
            Guid id,
            Guid itemId,
            ApprovalPathItemUpdateDto payload)
        {
            var request = new DbRequest<ApprovalPathsCriteria>(new ApprovalPathsCriteria() {
                Id = id,
                IncludeApprovalPathItems = true
            });
            var query = new GetApprovalPathsQuery(DbContext, request);
            var queryResponse = await query.ExecuteQueryAsync();
            if (queryResponse.Failed)
            {
                return ResponseEntityError<ApprovalPathItemDto>(new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResponse.ErrorMessage
                });
            }
            if (queryResponse.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<ApprovalPathItemDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            var approvalPath = queryResponse.Result.FirstOrDefault();
            var approvalPathItem = approvalPath.ApprovalPathItems
                .FirstOrDefault(item => item.Status == ActivationStatus.Active && item.Id == itemId);
            if (approvalPathItem == null)
            {
                return ResponseUnprocessableEntity<ApprovalPathItemDto>(
                    Resource.GetString(CoreResource.EntityNotFound, itemId));
            }

            approvalPathItem.Approver = null;
            Mapper.Map(payload, approvalPathItem);

            var command = new UpdateEntitiesCommand<ApprovalPathItem>(DbContext, approvalPathItem);
            var commandResponse = await command.ExecuteAsync();
            if (commandResponse.Failed)
            {
                return ResponseEntityError<ApprovalPathItemDto>(new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = commandResponse.ErrorMessage
                });
            }

            var updatedItem = Mapper.Map<ApprovalPathItemDto>(commandResponse.Result.FirstOrDefault());
            return ResponseEntity(updatedItem);
        }

        public async Task<ServiceEntityResponse<ApprovalPathItemDto>> DeleteApprovalPathItemAsync(
            Guid approvalPathId,
            Guid approvalPathItemId)
        {
            var approvalItemCriteria = new ApprovalPathItemsCriteria()
            {
                Id = approvalPathItemId,
                ApprovalPathId = approvalPathId
            };
            var dbRequest = new DbRequest<ApprovalPathItemsCriteria>(approvalItemCriteria);

            var approvalItemsQuery = new GetApprovalPathItemsQuery(DbContext, dbRequest);
            var approvalItemsResult = await approvalItemsQuery.ExecuteQueryAsync();
            if (approvalItemsResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approvalItemsResult.ErrorMessage
                };
                return ResponseEntityError<ApprovalPathItemDto>(error);
            }

            // Execute entity deletion
            var deleteRequest = new DeleteEntitiesCommand<ApprovalPathItem>(DbContext,
                approvalItemsResult.Result?.FirstOrDefault());
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = deleteResult.ErrorMessage
                };
                return ResponseEntityError<ApprovalPathItemDto>(error);
            }

            var approvalPathItemsResponse = await GetApprovalPathItemsAsync(approvalPathId, new DbRequest<ApprovalPathItemsCriteria>());
            if (approvalPathItemsResponse.IsSuccessful && !approvalPathItemsResponse.Data.IsNullOrEmpty())
            {
                var approvalPathItems = Mapper.Map<List<ApprovalPathItem>>(approvalPathItemsResponse.Data);
                UpdateSequenceNumber(approvalPathItems);

                var updateCommand = new UpdateEntitiesCommand<ApprovalPathItem>(DbContext, approvalPathItems.ToArray());
                await updateCommand.ExecuteAsync();
            }

            var mappedResult = Mapper.Map<ApprovalPathItemDto>(approvalItemsResult.Result?.FirstOrDefault());
            return ResponseEntity(mappedResult);
        }

        public async Task<ServiceEntityResponse<ApprovalPathItemDto>> DeactivateApprovalPathItemAsync(
            Guid approvalPathId,
            Guid approvalPathItemId)
        {
            var approvalItemCriteria = new ApprovalPathItemsCriteria()
            {
                ApprovalPathId = approvalPathId, SortByOrderNo = true
            };
            var dbRequest = new DbRequest<ApprovalPathItemsCriteria>(approvalItemCriteria);
            var approvalItemsQuery = new GetApprovalPathItemsQuery(DbContext, dbRequest);
            var approvalItemsResult = await approvalItemsQuery.ExecuteQueryAsync();
            if (approvalItemsResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approvalItemsResult.ErrorMessage
                };
                return ResponseEntityError<ApprovalPathItemDto>(error);
            }
            if (approvalItemsResult.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<ApprovalPathItemDto>(
                    Resource.GetString(CoreResource.EntityNotFound, approvalPathId));
            }

            var apprvalItems = approvalItemsResult.Result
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
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = commandResponse.ErrorMessage
                };
                return ResponseEntityError<ApprovalPathItemDto>(error);
            }

            var deactivatedEntityDto = Mapper.Map<ApprovalPathItemDto>(deactivatedEntity);
            return ResponseEntity(deactivatedEntityDto);
        }

        public async Task<ServiceCollectionResponse<ApprovalPathSummaryDto>> GetSummaryByModuleAsync(Guid moduleId)
        {
            var loggedUserId = UserContext.GetInstance().UserId;
            var approverRequest = new DbRequest<ApproversCriteria>(new ApproversCriteria() { UserId = loggedUserId });
            var approverQuery = new GetApproversQuery(DbContext, approverRequest);
            var approverResult = await approverQuery.ExecuteQueryAsync();
            if (approverResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(AdministrationResource.ApproverRetrieveByUserIdError)
                };
                return ResponseCollectionError<ApprovalPathSummaryDto>(error);
            }

            var approver = approverResult.Result.FirstOrDefault();
            if (approver == null)
                return ResponseEmptyCollection<ApprovalPathSummaryDto>();

            var approvalPathItemRequest = new DbRequest<ApprovalPathItemsCriteria>(new ApprovalPathItemsCriteria() {
                ApproverId = approver.Id
            });
            var approvalPathItemQuery = new GetApprovalPathItemsQuery(DbContext, approvalPathItemRequest);
            var approvalPathItemResult = await approvalPathItemQuery.ExecuteQueryAsync();
            if (approvalPathItemResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(AdministrationResource.ApprovalPathItemRetrieveByApproverIdError)
                };
                return ResponseCollectionError<ApprovalPathSummaryDto>(error);
            }

            var approvalPathIds = approvalPathItemResult.Result
                .Select(approvalPathItem => approvalPathItem.ApprovalPathId)
                .ToList();
            var userModuleApprovalPathRequest = new DbRequest<UserModuleApprovalPathsCriteria>(
                new UserModuleApprovalPathsCriteria()
                {
                    ApprovalPathIds = approvalPathIds
                });
            var userModuleApprovalPathQuery = new GetUserModuleApprovalPathsQuery(
                DbContext,
                userModuleApprovalPathRequest);
            var userModuleApprovalPathResult = await userModuleApprovalPathQuery.ExecuteQueryAsync();
            if (userModuleApprovalPathResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(
                        AdministrationResource.UserModuleApprovalPathRetrieveByApproverPathIdError)
                };
                return ResponseCollectionError<ApprovalPathSummaryDto>(error);
            }

            var userModuleApprovalPaths = userModuleApprovalPathResult.Result
                .Where(userModuleApprovalPath => userModuleApprovalPath.ModuleId == moduleId);
            var moduledApprovalPath = userModuleApprovalPaths
                .Select(userModuleApprovalPath => userModuleApprovalPath.ApprovalPathId)
                .Distinct()
                .ToList();
            var approvalPathItems = approvalPathItemResult.Result
                .Where(approvalPathItem => moduledApprovalPath
                .Contains(approvalPathItem.ApprovalPathId));

            var summaryList = approvalPathItems
                .AsEnumerable()
                .OrderBy(a => a.ApprovalOrderNumber)
                .Select(async approvalPathItem =>
                {
                    var approvers = new List<ApprovalPathItemDto>();
                    var request = new DbRequest<ApprovalPathItemsCriteria>(new ApprovalPathItemsCriteria()
                    {
                        ApprovalPathId = approvalPathItem.ApprovalPathId,
                        SortByOrderNo = true
                    });
                    var query = new GetApprovalPathItemsQuery(DbContext, request);
                    var response = await query.ExecuteQueryAsync();
                    if (!response.Failed && !response.Result.IsNullOrEmpty())
                        approvers.AddRange(Mapper.Map<IEnumerable<ApprovalPathItemDto>>(response.Result));

                    return new ApprovalPathSummaryDto()
                    {
                        ApprovalOrderNumber = approvalPathItem.ApprovalOrderNumber,
                        UserIds = userModuleApprovalPaths
                            .Where(userModuleApprovalPath =>
                                userModuleApprovalPath.ApprovalPathId == approvalPathItem.ApprovalPathId)
                            .Select(userModuleApprovalPath => userModuleApprovalPath.UserId),
                        ApprovalPaths = approvers
                    };
                })
                .Select(approvalPathItemAsync => approvalPathItemAsync.Result)
                .ToList();

            return ResponseCollection(summaryList, summaryList.Count());
        }

        public async Task<ServiceEntityResponse<ApprovalPathDetailsDto>> GetUserApprovalPathAsync(
            Guid userId,
            Guid moduleId)
        {
            var userApprovalRequest = new DbRequest<UserModuleApprovalPathsCriteria>(
                new UserModuleApprovalPathsCriteria()
                {
                    ModuleId = moduleId,
                    UserId = userId
                });
            var userApprovalQuery = new GetUserModuleApprovalPathsQuery(DbContext, userApprovalRequest);
            var userApprovalResponse = await userApprovalQuery.ExecuteQueryAsync();
            if (userApprovalResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = userApprovalResponse.ErrorMessage
                };
                return ResponseEntityError<ApprovalPathDetailsDto>(error);
            }
            if (userApprovalResponse.Result.IsNullOrEmpty())
                return ResponseEntity<ApprovalPathDetailsDto>(null);

            var approvalPathRequest = new DbRequest<ApprovalPathsCriteria>(new ApprovalPathsCriteria()
            {
                Id = userApprovalResponse.Result.FirstOrDefault().ApprovalPathId,
                IncludeApprovalPathItems = true
            });
            var approvalPathQuery = new GetApprovalPathsQuery(DbContext, approvalPathRequest);
            var approvalPathResponse = await approvalPathQuery.ExecuteQueryAsync();
            if (approvalPathResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approvalPathResponse.ErrorMessage
                };
                return ResponseEntityError<ApprovalPathDetailsDto>(error);
            }

            var mappedResult = Mapper.Map<ApprovalPathDetailsDto>(approvalPathResponse.Result.FirstOrDefault());
            return ResponseEntity(mappedResult);
        }

        public async Task<ServiceCollectionResponse<ApprovalPathDetailsDto>> GetEntitiesByApproverAsync(
            Guid approverId)
        {
            var itemRequest = new DbRequest<ApprovalPathItemsCriteria>(new ApprovalPathItemsCriteria()
            {
                ApproverId = approverId
            });
            var itemQuery = new GetApprovalPathItemsQuery(DbContext, itemRequest);
            var itemResponse = await itemQuery.ExecuteQueryAsync();
            if (itemResponse.Failed)
            {
                return ResponseCollectionError<ApprovalPathDetailsDto>(new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = itemResponse.ErrorMessage
                });
            }
            if (itemResponse.Result.IsNullOrEmpty())
            {
                return ResponseEmptyCollection<ApprovalPathDetailsDto>();
            }

            var approvalPathIds = itemResponse.Result.Select(item => item.ApprovalPathId).Distinct().ToList();
            var pathRequest = new DbRequest<ApprovalPathsCriteria>(new ApprovalPathsCriteria()
            {
                Ids = approvalPathIds,
                IncludeApprovalPathItems = true
            });
            var pathQuery = new GetApprovalPathsQuery(DbContext, pathRequest);
            var pathResponse = await pathQuery.ExecuteQueryAsync();
            if (pathResponse.Failed)
            {
                return ResponseCollectionError<ApprovalPathDetailsDto>(new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = pathResponse.ErrorMessage
                });
            }

            var entities = Mapper.Map<List<ApprovalPathDetailsDto>>(pathResponse.Result);
            return ResponseCollection(entities, pathResponse.TotalCount);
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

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
        EntityServiceBase<AdministrationDbContext,
            ApprovalPath,
            ApprovalPathDto,
            ApprovalPathDetailsDto,
            ApprovalPathCreateDto,
            ApprovalPathUpdateDto,
            ApprovalPathsCriteria>, IApprovalPathService
    {
        public ApprovalPathService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper) { }

        public override async Task<ServiceEntityResponse<ApprovalPathDetailsDto>> GetEntityAsync(Guid id)
        {
            var approvalPathsCriteria = new ApprovalPathsCriteria()
            {
                Id = id,
                IncludeApprovalPathItems = true,
                IncludeUser = true,
                SortApprovalItems = true
            };
            var dbRequest = new DbRequest<ApprovalPathsCriteria>(approvalPathsCriteria);
            var approvalPathsQuery = new GetApprovalPathsQuery(DbContext, dbRequest);
            var approvalPathsResult = await approvalPathsQuery.ExecuteQueryAsync();
            if (approvalPathsResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approvalPathsResult.ErrorMessage
                };
                return ResponseEntityError<ApprovalPathDetailsDto>(error);
            }

            var mappedResult = Mapper.Map<ApprovalPathDetailsDto>(
                approvalPathsResult.Result.FirstOrDefault());
            return ResponseEntity(mappedResult);
        }

        public override async Task<ServiceEntityResponse<ApprovalPathDetailsDto>> CreateEntityAsync(
            ApprovalPathCreateDto createEntity)
        {
            var approvalPath = Mapper.Map<ApprovalPathCreateDto, ApprovalPath>(createEntity);
            var approvalPathCreate = new CreateEntitiesCommand<ApprovalPath>(DbContext, approvalPath);
            var approvalPathResult = await approvalPathCreate.ExecuteAsync();
            if (approvalPathResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<ApprovalPathDetailsDto>(error);
            }

            return ResponseEntity(Mapper.Map<ApprovalPathDetailsDto>(approvalPathResult.Result.FirstOrDefault()));
        }

        public override async Task<ServiceEntityResponse<ApprovalPathDetailsDto>> UpdateEntityAsync(
            Guid id, ApprovalPathUpdateDto updateEntity)
        {
            // Clear the approval path items first before we update the entity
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
            var queryRequest = new GetEntitiesQuery<ApprovalPath, ApprovalPathsCriteria>(DbContext, request);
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

        public async Task<ServiceCollectionResponse<ApprovalPathItemDto>> GetApprovalPathItemsAsync(
            Guid approvalPathId,
            DbRequest<ApprovalPathItemsCriteria> request)
        {
            request.Criteria.ApprovalPathId = approvalPathId;
            request.Criteria.IncludeApprover = true;
            request.Criteria.IncludeUser = true;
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

            var mappedResult = Mapper.Map<ApprovalPathItemDto>(approvalItemsResult.Result?.FirstOrDefault());
            return ResponseEntity(mappedResult);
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
                        IncludeApprover = true,
                        IncludeUser = true,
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
                return ResponseUnprocessableEntity<ApprovalPathDetailsDto>(string.Empty);

            var approvalPathRequest = new DbRequest<ApprovalPathsCriteria>(new ApprovalPathsCriteria()
            {
                Id = userApprovalResponse.Result.FirstOrDefault().ApprovalPathId,
                IncludeApprovalPathItems = true,
                IncludeUser = true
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
    }
}

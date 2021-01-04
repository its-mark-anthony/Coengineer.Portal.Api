using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Administration.DataLayer;
using System.Linq;

namespace Coengineer.Portal.Administration
{
    public class ApproverService
        : EntityServiceBase<AdministrationDbContext,
            Approver,
            ApproverDto,
            ApproverDto,
            ApproverCreateDto,
            ApproverUpdateDto,
            ApproversCriteria>, IApproverService
    {
        public ApproverService(AdministrationDbContext context, IMapper mapper)
            : base(context, mapper) { }


        public override async Task<ServiceCollectionResponse<ApproverDto>> GetEntitiesAsync(
            DbRequest<ApproversCriteria> request)
        {
            request.Criteria.IncludeUser = true;
            var approverQuery = new GetApproversQuery(DbContext, request);
            var approverResult = await approverQuery.ExecuteQueryAsync();
            if (approverResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approverResult.ErrorMessage
                };
                return ResponseCollectionError<ApproverDto>(error);
            }

            var mappedResult = Mapper.Map<List<ApproverDto>>(approverResult.Result);
            return ResponseCollection(mappedResult, approverResult.TotalCount);
        }

        public override async Task<ServiceEntityResponse<ApproverDto>> GetEntityAsync(Guid id)
        {
            var approverCriteria = new ApproversCriteria()
            {
                Id = id,
                IncludeUser = true
            };
            var request = new DbRequest<ApproversCriteria>(approverCriteria);
            var approverQuery = new GetApproversQuery(DbContext, request);
            var approverResult = await approverQuery.ExecuteQueryAsync();
            if (approverResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approverResult.ErrorMessage
                };
                return ResponseEntityError<ApproverDto>(error);
            }

            var mappedResult = Mapper.Map<ApproverDto>(approverResult.Result);
            return ResponseEntity(mappedResult);
        }


        public async Task<ServiceCollectionResponse<ApprovalPathSummaryDto>> GetPathSummaryAsync(Guid moduleId)
        {
            var loggedUserId = UserContext.GetInstance().UserId;
            var approverCriteria = new ApproversCriteria() { UserId = loggedUserId };
            var approverRequest = new DbRequest<ApproversCriteria>(approverCriteria);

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

            var approvalPathItemQuery = new GetApprovalPathItemsByApproverIdQuery(DbContext, approver.Id);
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

            var approvalPathIds = approvalPathItemResult.Result.Select(approvalPathItem => approvalPathItem.ApprovalPathId);
            var userModuleApprovalPathCriteria = new UserModuleApprovalPathsCriteria()
            {
                ApprovalPathIds = approvalPathIds
            };
            var userModuleApprovalPathRequest = new DbRequest<UserModuleApprovalPathsCriteria>(userModuleApprovalPathCriteria);

            var userModuleApprovalPathQuery = new GetUserModuleApprovalPathsQuery(DbContext, userModuleApprovalPathRequest);
            var userModuleApprovalPathResult = await userModuleApprovalPathQuery.ExecuteQueryAsync();
            if (userModuleApprovalPathResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(AdministrationResource.UserModuleApprovalPathRetrieveByApproverPathIdError)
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
                .OrderBy(a => a.ApprovalOrderNumber)
                .Select(async approvalPathItem =>
                {
                    var approvers = new List<ApprovalPathItemDto>();
                    var criteria = new ApprovalPathItemsCriteria()
                    {
                        ApprovalPathId = approvalPathItem.ApprovalPathId,
                        IncludeApprover = true,
                        IncludeUser = true
                    };
                    var dbRequest = new DbRequest<ApprovalPathItemsCriteria>(criteria);

                    var query = new GetApprovalPathItemsQuery(DbContext, dbRequest);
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

        public async Task<ServiceEntityResponse<ApproverDto>> GetApproverByUserIdAsync(Guid userId)
        {
            var queryCriteria = new ApproversCriteria() { UserId = userId };
            var queryRequest = new DbRequest<ApproversCriteria>(queryCriteria);
            var query = new GetApproversQuery(DbContext, queryRequest);
            var result = await query.ExecuteQueryAsync();
            if (result.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(AdministrationResource.ApproverRetrieveByUserIdError)
                };
                return ResponseEntityError<ApproverDto>(error);
            }

            var mappedResult = Mapper.Map<ApproverDto>(result.Result.FirstOrDefault());
            return ResponseEntity(mappedResult);
        }

        public async Task<ServiceCollectionResponse<UserDto>> GetAvailableUsersAsync()
        {
            var queryCriteria = new UsersCriteria()
            {
                AvailableForApprover = true
            };
            var queryRequest = new DbRequest<UsersCriteria>(queryCriteria);
            var query = new GetUsersQuery(DbContext, queryRequest);
            var queryResult = await query.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return ResponseCollectionError<UserDto>(error);
            }

            var mappedResult = Mapper.Map<IEnumerable<UserDto>>(queryResult.Result);
            return ResponseCollection(mappedResult.ToList(), queryResult.TotalCount);
        }
    }
}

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
            ApproverUpdateDto>, IApproverService
    {
        private readonly AdministrationDbContext _context;
        private readonly IMapper _mapper;

        public ApproverService(AdministrationDbContext context, IMapper mapper)
            : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public override async Task<ServiceCollectionResponse<ApproverDto>> GetEntitiesAsync(DbRequest request)
        {
            var approverCriteria = new ApproversCriteria()
            {
                IncludeUser = true
            };
            var approverQuery = new GetApproversQuery(_context, approverCriteria, request);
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

            var mappedResult = _mapper.Map<List<ApproverDto>>(approverResult.Result);
            return ResponseCollection(mappedResult, approverResult.TotalCount);
        }

        public override async Task<ServiceEntityResponse<ApproverDto>> GetEntityAsync(Guid id)
        {
            var approverCriteria = new ApproversCriteria()
            {
                Id = id,
                IncludeUser = true
            };
            var approverQuery = new GetApproversQuery(_context, approverCriteria);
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

            var mappedResult = _mapper.Map<ApproverDto>(approverResult.Result);
            return ResponseEntity(mappedResult);
        }


        public async Task<ServiceCollectionResponse<ApprovalPathSummaryDto>> GetPathSummaryAsync(Guid moduleId)
        {
            try
            {
                var loggedUserId = UserContext.GetInstance().UserId;

                var approverCriteria = new ApproversCriteria() { UserId = loggedUserId };
                var approverQuery = new GetApproversQuery(_context, approverCriteria);
                var approverResult = await approverQuery.ExecuteQueryAsync();
                if (approverResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(AdministrationResource.ApproverRetrieveByUserIdError)
                    };
                    return ResponseCollectionError<ApprovalPathSummaryDto>(error);
                }
                if (approverResult.Result == null)
                {
                    return ResponseEmptyCollection<ApprovalPathSummaryDto>();
                }
                var approver = approverResult.Result.FirstOrDefault();

                var approvalPathItemQuery = new GetApprovalPathItemsByApproverIdQuery(_context, approver.Id);
                var approvalPathItemResult = await approvalPathItemQuery.ExecuteQueryAsync();
                if (approvalPathItemResult.Failed)
                {
                    var error = new ErrorBase() {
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
                var userModuleApprovalPathQuery = new GetUserModuleApprovalPathsQuery(_context, userModuleApprovalPathCriteria);
                var userModuleApprovalPathResult = await userModuleApprovalPathQuery.ExecuteQueryAsync();
                if (userModuleApprovalPathResult.Failed)
                {
                    var error = new ErrorBase() {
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
                    .Select(approvalPathItem => new ApprovalPathSummaryDto() {
                        ApprovalOrderNumber = approvalPathItem.ApprovalOrderNumber,
                        UserIds = userModuleApprovalPaths
                            .Where(userModuleApprovalPath => userModuleApprovalPath.ApprovalPathId == approvalPathItem.ApprovalPathId)
                            .Select(userModuleApprovalPath => userModuleApprovalPath.UserId)
                    });

                return ResponseCollection(summaryList.ToList(), summaryList.Count());
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<ApprovalPathSummaryDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ApproverDto>> GetApproverByUserIdAsync(Guid userId)
        {
            try
            {
                var queryCriteria = new ApproversCriteria() { UserId = userId };
                var query = new GetApproversQuery(_context, queryCriteria);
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

                var mappedResult = _mapper.Map<ApproverDto>(result.Result.FirstOrDefault());
                return ResponseEntity(mappedResult);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ApproverDto>(error);
            }
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration
{
    public class ApprovalHistoryService
        : EntityServiceBase<AdministrationDbContext>, IApprovalHistoryService
    {
        private readonly IUserService _userService;
        private readonly IApproverService _approverService;

        public ApprovalHistoryService(
            IUserService userService,
            IApproverService approverService,
            AdministrationDbContext context,
            IMapper mapper)
            : base(context, mapper)
        {
            _userService = userService;
            _approverService = approverService;
        }

        public async Task<Response<List<ApprovalHistoryDto>>> GetApprovalHistoriesAsync(
            Request<ApprovalHistoriesCriteria> request)
        {
            var query = new GetApprovalHistoriesQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<List<ApprovalHistoryDto>>.BadRequestError(error);
            }

            var entities = Mapper.Map<List<ApprovalHistoryDto>>(response.Data);
            var userIds = entities
                .Where(history => !history.ApproverId.HasValue)
                .Select(history => history.UserId)
                .Distinct();
            var approverIds = entities
                .Where(history => history.ApproverId.HasValue)
                .Select(history => history.ApproverId.Value)
                .Distinct();

            var userResponse = await _userService.GetUsersAsync(new Request<UsersCriteria>(
                new UsersCriteria()
                {
                    Ids = userIds
                }));
            var approverResponse = await _approverService.GetApproversAsync(new Request<ApproversCriteria>(
                new ApproversCriteria()
                {
                    Ids = approverIds,
                    ActiveUsersOnly = false
                }));

            entities.ForEach(history =>
            {
                history.CreatedBy = history.ApproverId.HasValue ?
                    (approverResponse.Data.FirstOrDefault(
                        approver => approver.Id.Equals(history.ApproverId.Value))?.Name ?? string.Empty) :
                    (userResponse.Data.FirstOrDefault(
                        user => user.Id.Equals(history.UserId))?.FullName ?? string.Empty);
            });

            return Response<List<ApprovalHistoryDto>>.Success(entities, response.TotalCount);
        }

        public async Task<Response<ApprovalHistoryStatisticsDto>> GetApprovalStatisticsAsync(
            Request<ApprovalHistoriesCriteria> request)
        {
            request.Criteria.ActionStatuses = new[] { ApprovalAction.Approve, ApprovalAction.Reject };

            var query = new GetApprovalHistoriesQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<ApprovalHistoryStatisticsDto>.BadRequestError(error);
            }

            var entities = Mapper.Map<List<ApprovalHistoryDto>>(response.Data);
            var historyStatistics = new ApprovalHistoryStatisticsDto()
            {
                Approvals = entities.Where(entity => entity.ActionStatus == ApprovalAction.Approve)
                    .GroupBy(entity => entity.EntityId)
                    .Count(),
                Rejections = entities.Where(entity => entity.ActionStatus == ApprovalAction.Reject)
                    .GroupBy(entity => entity.EntityId)
                    .Count()
            };

            return Response<ApprovalHistoryStatisticsDto>.Success(historyStatistics);
        }

        public async Task<Response<List<ApprovalHistoryDto>>> GetLatestApprovalHistoriesAsync(
            Request<ApprovalHistoriesCriteria> request)
        {
            var query = new GetApprovalHistoriesQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<List<ApprovalHistoryDto>>.BadRequestError(error);
            }

            var histories = Mapper.Map<List<ApprovalHistoryDto>>(response.Data);
            var latestHistories = histories
                .OrderBy(history => history.ApprovedOn)
                .GroupBy(history => history.EntityId)
                .Select(historyPerEntity => historyPerEntity.LastOrDefault())
                .ToList();

            return Response<List<ApprovalHistoryDto>>.Success(latestHistories, latestHistories.Count);
        }

        public async Task<Response<List<EntityStatusDto>>> GetEntityStatusesAsync(
            Request<EntityStatusCriteria> request)
        {
            var query = new GetEntityStatusesQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<List<EntityStatusDto>>.BadRequestError(error);
            }

            var entitiesStatus = Mapper.Map<List<EntityStatusDto>>(response.Data);
            return Response<List<EntityStatusDto>>.Success(entitiesStatus, entitiesStatus.Count);
        }
    }
}

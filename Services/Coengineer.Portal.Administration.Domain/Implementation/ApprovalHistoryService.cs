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
        : EntityServiceBase<AdministrationDbContext,
            ApprovalHistory,
            ApprovalHistoryDto,
            ApprovalHistoryDto,
            ApprovalHistoryCreateDto,
            ApprovalHistoryUpdateDto,
            ApprovalHistoriesCriteria>,
        IApprovalHistoryService
    {
        public ApprovalHistoryService(AdministrationDbContext context, IMapper mapper)
            : base(context, mapper) { }

        public override async Task<ServiceCollectionResponse<ApprovalHistoryDto>> GetEntitiesAsync(
            DbRequest<ApprovalHistoriesCriteria> request)
        {
            var query = new GetApprovalHistoriesQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return ResponseCollectionError<ApprovalHistoryDto>(error);
            }

            var entities = Mapper.Map<List<ApprovalHistoryDto>>(response.Result);
            return ResponseCollection(entities, response.TotalCount);
        }

        public async Task<ServiceEntityResponse<ApprovalHistoryStatisticsDto>> GetApprovalStatisticsAsync(
            DbRequest<ApprovalHistoriesCriteria> request)
        {
            request.Criteria.Statuses = new[] { ApprovalStatus.Approved, ApprovalStatus.Rejected };

            var query = new GetApprovalHistoriesQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return ResponseEntityError<ApprovalHistoryStatisticsDto>(error);
            }

            var entities = Mapper.Map<List<ApprovalHistoryDto>>(response.Result);
            var historyStatistics = new ApprovalHistoryStatisticsDto()
            {
                Approvals = entities.Where(entity => entity.Status == ApprovalStatus.Approved)
                    .GroupBy(entity => entity.EntityId)
                    .Count(),
                Rejections = entities.Where(entity => entity.Status == ApprovalStatus.Rejected)
                    .GroupBy(entity => entity.EntityId)
                    .Count()
            };

            return ResponseEntity(historyStatistics);
        }

        public async Task<ServiceCollectionResponse<ApprovalHistoryDto>> GetLatestApprovalHistoriesAsync(
            DbRequest<ApprovalHistoriesCriteria> request)
        {
            var query = new GetApprovalHistoriesQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return ResponseCollectionError<ApprovalHistoryDto>(error);
            }

            var histories = Mapper.Map<List<ApprovalHistoryDto>>(response.Result);
            var latestHistories = histories.GroupBy(history => history.EntityId)
                .Select(historyPerEntity => historyPerEntity.LastOrDefault())
                .ToList();

            return ResponseCollection(latestHistories, latestHistories.Count);
        }
    }
}

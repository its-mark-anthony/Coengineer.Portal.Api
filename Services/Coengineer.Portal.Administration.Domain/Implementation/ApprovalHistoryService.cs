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
        public ApprovalHistoryService(AdministrationDbContext context, IMapper mapper)
            : base(context, mapper) { }

        public async Task<ServiceCollectionResponse<ApprovalHistoryDto>> GetEntitiesAsync(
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
            request.Criteria.ActionStatuses = new[] { ActionStatus.Approve, ActionStatus.Reject };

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
                Approvals = entities.Where(entity => entity.ActionStatus == ActionStatus.Approve)
                    .GroupBy(entity => entity.EntityId)
                    .Count(),
                Rejections = entities.Where(entity => entity.ActionStatus == ActionStatus.Reject)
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

        public async Task<ServiceEntityResponse<ApprovalHistoryDto>> CreateEntityAsync(
            ApprovalHistoryCreateDto payload)
        {
            var entity = Mapper.Map<ApprovalHistory>(payload);
            var command = new CreateEntitiesCommand<ApprovalHistory>(DbContext, entity);
            var response = await command.ExecuteAsync();
            if (response.Failed)
            {
                return ResponseEntityError<ApprovalHistoryDto>(new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                });
            }

            var createdEntity = Mapper.Map<ApprovalHistoryDto>(response.Result.FirstOrDefault());
            return ResponseEntity(createdEntity);
        }

        public async Task<ServiceCollectionResponse<EntityStatusDto>> GetEntitiesStatusAsync(
            DbRequest<EntityStatusCriteria> request)
        {
            var query = new GetEntityStatusesQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                return ResponseCollectionError<EntityStatusDto>(new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                });
            }

            var entitiesStatus = Mapper.Map<List<EntityStatusDto>>(response.Result);
            return ResponseCollection(entitiesStatus, entitiesStatus.Count);
        }
    }
}

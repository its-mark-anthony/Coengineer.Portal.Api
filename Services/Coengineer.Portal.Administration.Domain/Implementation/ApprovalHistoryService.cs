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

        public async Task<Response<List<ApprovalHistoryDto>>> GetEntitiesAsync(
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
            return Response<List<ApprovalHistoryDto>>.Success(entities, response.TotalCount);
        }

        public async Task<Response<ApprovalHistoryStatisticsDto>> GetApprovalStatisticsAsync(
            Request<ApprovalHistoriesCriteria> request)
        {
            request.Criteria.ActionStatuses = new[] { ActionStatus.Approve, ActionStatus.Reject };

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
                Approvals = entities.Where(entity => entity.ActionStatus == ActionStatus.Approve)
                    .GroupBy(entity => entity.EntityId)
                    .Count(),
                Rejections = entities.Where(entity => entity.ActionStatus == ActionStatus.Reject)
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
            var latestHistories = histories.GroupBy(history => history.EntityId)
                .Select(historyPerEntity => historyPerEntity.LastOrDefault())
                .ToList();

            return Response<List<ApprovalHistoryDto>>.Success(latestHistories, latestHistories.Count);
        }

        public async Task<Response<ApprovalHistoryDto>> CreateEntityAsync(
            ApprovalHistoryCreateDto payload)
        {
            var entity = Mapper.Map<ApprovalHistory>(payload);
            var command = new CreateEntitiesCommand<ApprovalHistory>(DbContext, entity);
            var response = await command.ExecuteAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<ApprovalHistoryDto>.BadRequestError(error);
            }

            var createdEntity = Mapper.Map<ApprovalHistoryDto>(response.Data.FirstOrDefault());
            return Response<ApprovalHistoryDto>.Success(createdEntity);
        }

        public async Task<Response<List<EntityStatusDto>>> GetEntitiesStatusAsync(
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

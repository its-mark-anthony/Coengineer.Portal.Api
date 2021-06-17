using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.JobCore;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public class ApprovalService : EntityServiceBase<AdministrationDbContext>, IApprovalService
    {
        private readonly IEventBus _eventBus;

        public ApprovalService(
            AdministrationDbContext context,
            IMapper mapper,
            IEventBus eventBus)
                : base(context, mapper)
        {
            _eventBus = eventBus;
        }

        public async Task<Response<JobSummaryDto>> DispatchApprovalActionsAsync(ApprovalActionRequestsDto request)
        {
            // Create Associated Job
            var jobProcess = JobFactoryManager
                .InitializeFactories(_eventBus)
                .GetJobFactory(JobType.Approval);
            var job = jobProcess.GetJobInfo();

            var eventPayload = new ExecuteApprovalActionEvent()
            {
                ApproverUserId = UserContext.GetInstance().UserId,
                Requests = request.Data,
                JobSummary = new JobSummaryDto()
                {
                    Id = job.Id.Value,
                    Type = JobType.Approval,
                    ReferenceObject = request.ReferenceObject
                }
            };
            _eventBus.Publish(eventPayload);

            return await Task.Run(() => Response<JobSummaryDto>.Success(eventPayload.JobSummary));
        }

        public async Task<Response<List<ApproverDto>>> GetApproversAsync(Request<ApproversCriteria> request)
        {
            var approverQuery = new GetApproversQuery(DbContext, request);
            var approverResult = await approverQuery.ExecuteQueryAsync();
            if (approverResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approverResult.ErrorMessage
                };
                return Response<List<ApproverDto>>.BadRequestError(error);
            }

            var mappedResult = Mapper.Map<List<ApproverDto>>(approverResult.Data);
            return Response<List<ApproverDto>>.Success(mappedResult, approverResult.TotalCount);
        }

        public async Task<Response<List<ApprovalHistoryDto>>> GetApprovalHistoriesAsync(
            Request<ApprovalHistoriesCriteria> request)
        {
            var query = new GetApprovalHistoriesQuery(DbContext, request);
            var queryResult = await query.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<List<ApprovalHistoryDto>>.BadRequestError(error);
            }

            var mappedResult = Mapper.Map<List<ApprovalHistoryDto>>(queryResult.Data);
            return Response<List<ApprovalHistoryDto>>.Success(mappedResult, queryResult.TotalCount);
        }

        public async Task<Response<List<ApprovalStatusDto>>> GetApprovalStatusesAsync(ApprovalStatusesRequestDto request)
        {
            var userInstance = await UserContext.GetInstanceAsync();
            var query = new GetApprovalStatusesQuery(DbContext, request, userInstance.UserId);
            var queryResult = await query.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<List<ApprovalStatusDto>>.BadRequestError(error);
            }

            var mappedResult = Mapper.Map<List<ApprovalStatusDto>>(queryResult.Data);
            return Response<List<ApprovalStatusDto>>.Success(mappedResult, queryResult.TotalCount);
        }

        public async Task<Response<ApprovalStatusDto>> GetApprovalStatusAsync(ApprovalStatusRequestDto request)
        {
            var userInstance = await UserContext.GetInstanceAsync();
            var queryRequest = new ApprovalStatusesRequestDto()
            {
                Data = new List<ApprovalStatusRequestDto>()
                {
                    request
                }
            };
            var query = new GetApprovalStatusesQuery(DbContext, queryRequest, userInstance.UserId);
            var queryResult = await query.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<ApprovalStatusDto>.BadRequestError(error);
            }

            var mappedResult = Mapper.Map<ApprovalStatusDto>(queryResult.Data?.FirstOrDefault());
            return Response<ApprovalStatusDto>.Success(mappedResult, queryResult.TotalCount);
        }

        public async Task<Response<List<ApprovalQueueDto>>> GetApprovalQueueAsync(Request<ApprovalQueueCriteria> request)
        {
            var query = new GetApprovalQueuesQuery(DbContext, request);
            var queryResult = await query.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<List<ApprovalQueueDto>>.BadRequestError(error);
            }

            var mappedResult = Mapper.Map<List<ApprovalQueueDto>>(queryResult.Data);
            return Response<List<ApprovalQueueDto>>.Success(mappedResult, queryResult.TotalCount);
        }

        public async Task<Response<ApprovalStatisticsDto>> GetApprovalStatistics(ApprovalStatisticsRequestDto request)
        {
            var userId = UserContext.GetInstance().UserId;
            var query = new GetApprovalStatisticsQuery(DbContext, userId, request);
            var queryResult = await query.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<ApprovalStatisticsDto>.BadRequestError(error);
            }

            var mappedResult = Mapper.Map<ApprovalStatisticsDto>(queryResult.Data?.FirstOrDefault());
            return Response<ApprovalStatisticsDto>.Success(mappedResult, queryResult.TotalCount);
        }
    }
}

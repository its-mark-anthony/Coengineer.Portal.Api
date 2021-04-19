using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.JobCore;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Timesheet.DataLayer;
using NodaTime;

namespace Coengineer.Portal.Timesheet.Domain
{
    public class TimeoffService
        : EntityServiceBase<TimesheetDbContext>, ITimeoffService
    {
        private readonly IEventBus _eventBus;

        public TimeoffService(
            TimesheetDbContext context,
            IEventBus eventBus,
            IMapper mapper)
                : base(context, mapper)
        {
            _eventBus = eventBus;
        }

        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> GetEntityAsync(Guid id)
        {
            var request = new DbRequest<TimeoffsCriteria>(new TimeoffsCriteria() { Id = id });
            var queryRequest = new GetTimeoffsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }

            return ResponseEntity(Mapper.Map<TimeoffDetailsDto>(queryResult.Result.FirstOrDefault()));
        }

        public async Task<ServiceCollectionResponse<TimeoffDto>> GetEntitiesAsync(
            DbRequest<TimeoffsCriteria> request)
        {
            request.Criteria.SortTimeoff = true;
            var queryRequest = new GetTimeoffsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();

            if (queryResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<TimeoffDto>(error);
            }

            return ResponseCollection(Mapper.Map<List<TimeoffDto>>(queryResult.Result), queryResult.TotalCount);
        }

        public async Task<ServiceCollectionResponse<TimeoffDetailsDto>> CreateTimeOffRangeAsync(
            TimeoffCreateDetailsDto createEntity)
        {
            var isDateOverlap = await CheckTimeoffDateOverlap(
                createEntity.DateFrom,
                createEntity.DateTo,
                createEntity.Ids);
            if (isDateOverlap)
            {
                return ResponseUnprocessableEntities<TimeoffDetailsDto>(
                    Resource.GetString(CoreResource.UnprocessableEntityError));
            }
            var payloads = new List<Timeoff>();
            var betweenDates = NodatimeUtility.GetDatesInBetween(createEntity.DateFrom, createEntity.DateTo);
            foreach (var date in betweenDates)
            {
                var payload = Mapper.Map<Timeoff>(createEntity);
                payload.DateEntry = date;
                payloads.Add(payload);
            }
            var createRequest = new CreateEntitiesCommand<Timeoff>(DbContext, payloads.ToArray());
            var createResult = await createRequest.ExecuteAsync();
            if (createResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(TimeoffResource.TimeoffCreationError)
                };
                return ResponseCollectionError<TimeoffDetailsDto>(error);
            }

            var createdEntities = Mapper.Map<List<TimeoffDetailsDto>>(createResult.Result);
            foreach (var createdEntity in createdEntities)
            {
                var approvalHistory = new ApprovalHistoryCreateDto()
                {
                    ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                    ModuleCode = ModuleCode.Timeoff,
                    ActionStatus = ActionStatus.Submit,
                    EntityStatus = ApprovalStatus.WaitingForApproval,
                    EntityId = createdEntity.Id,
                    UserId = UserContext.GetInstance().UserId
                };

                var approvalJobProcess = JobFactoryManager<ApprovalHistoryCreateDto>
                    .InitializeFactories(_eventBus)
                    .GetJobFactory(JobType.CreateTimeoff);
                var job = approvalJobProcess.GetJobInfo();

                _eventBus.Publish(new CreateApprovalHistoryEvent()
                {
                    ApprovalHistoryCreate = approvalHistory,
                    JobId = job.Id.Value,
                    JobType = JobType.CreateTimeoff
                });

                createdEntity.JobSummary = new JobSummaryDto() { Id = job.Id.Value, Type = job.Type };
            }

            return ResponseCollection(createdEntities, createResult.TotalCount);
        }

        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> UpdateEntityAsync(
            Guid id,
            TimeoffUpdateDto updateEntity)
        {
            var request = new DbRequest<TimeoffsCriteria>(new TimeoffsCriteria() { Id = id });
            var queryRequest = new GetTimeoffsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }

            if (queryResult.Result.IsNullOrEmpty())
                return ResponseUnprocessableEntity<TimeoffDetailsDto>(Resource.GetString(CoreResource.EntityNotFound, id));

            var timeoff = queryResult.Result.FirstOrDefault();
            Mapper.Map(updateEntity, timeoff);

            var updateRequest = new UpdateEntitiesCommand<Timeoff>(DbContext, timeoff);
            var updateResult = await updateRequest.ExecuteAsync();

            if (updateResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(TimeoffResource.TimeoffUpdateError)
                };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }

            var approvalHistory = new ApprovalHistoryCreateDto()
            {
                ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleCode = ModuleCode.Timeoff,
                EntityStatus = ApprovalStatus.WaitingForApproval,
                ActionStatus = ActionStatus.Submit,
                EntityId = timeoff.Id,
                UserId = timeoff.UserId
            };

            var approvalJobProcess = JobFactoryManager<ApprovalHistoryCreateDto>
                .InitializeFactories(_eventBus)
                .GetJobFactory(JobType.UpdateTimeoff);
            var job = approvalJobProcess.GetJobInfo();

            _eventBus.Publish(new CreateApprovalHistoryEvent()
            {
                ApprovalHistoryCreate = approvalHistory,
                JobId = job.Id.Value,
                JobType = JobType.UpdateTimeoff
            });

            var entityResponse = await GetEntityAsync(id);
            entityResponse.Data.JobSummary = new JobSummaryDto() { Id = job.Id.Value, Type = job.Type };

            return entityResponse;
        }

        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> DeleteEntityAsync(Guid id)
        {
            var request = new DbRequest<TimeoffsCriteria>(new TimeoffsCriteria() { Id = id });
            var queryRequest = new GetTimeoffsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }

            if (queryResult.Result.IsNullOrEmpty())
                return ResponseUnprocessableEntity<TimeoffDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));

            var timeoff = queryResult.Result.FirstOrDefault();
            var deleteRequest = new DeleteEntitiesCommand<Timeoff>(DbContext, timeoff);
            var deleteResult = await deleteRequest.ExecuteAsync();

            if (deleteResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(TimeoffResource.TimeoffDeletionError)
                };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }

            return ResponseEntity(Mapper.Map<TimeoffDetailsDto>(deleteResult.Result));
        }

        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> CancelTimeoffAsync(Guid id)
        {
            var approvalHistory = new ApprovalHistoryCreateDto()
            {
                ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleCode = ModuleCode.Timeoff,
                EntityStatus = ApprovalStatus.Cancelled,
                ActionStatus = ActionStatus.Cancel,
                EntityId = id,
                UserId = UserContext.GetInstance().UserId
            };

            var approvalJobProcess = JobFactoryManager<ApprovalHistoryCreateDto>
                .InitializeFactories(_eventBus)
                .GetJobFactory(JobType.CancelTimeoff);
            var job = approvalJobProcess.GetJobInfo();

            _eventBus.Publish(new CreateApprovalHistoryEvent()
            {
                ApprovalHistoryCreate = approvalHistory,
                JobId = job.Id.Value,
                JobType = JobType.CancelTimeoff
            });

            var entityResponse = await GetEntityAsync(id);
            entityResponse.Data.JobSummary = new JobSummaryDto() { Id = job.Id.Value, Type = job.Type };

            return entityResponse;
        }

        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> ApproveTimeoffAsync(Guid id, TimeoffApproveDto approveDetails)
        {
            var approvalHistory = new ApprovalHistoryCreateDto()
            {
                ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleCode = ModuleCode.Timeoff,
                EntityStatus = approveDetails.ApprovalStatus,
                ActionStatus = ActionStatus.Approve,
                EntityId = id,
                ApproverId = approveDetails.ApproverId,
                Comment = approveDetails.StatusUpdate.Comment,
                UserId = approveDetails.UserId
            };

            var approvalJobProcess = JobFactoryManager<ApprovalHistoryCreateDto>
                .InitializeFactories(_eventBus)
                .GetJobFactory(JobType.ApproveTimeoff);
            var job = approvalJobProcess.GetJobInfo();

            _eventBus.Publish(new CreateApprovalHistoryEvent()
            {
                ApprovalHistoryCreate = approvalHistory,
                JobId = job.Id.Value,
                JobType = JobType.ApproveTimeoff
            });

            var entityResponse = await GetEntityAsync(id);
            entityResponse.Data.JobSummary = new JobSummaryDto() { Id = job.Id.Value, Type = job.Type };

            return entityResponse;
        }

        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> RejectTimeoffAsync(Guid id, TimeoffRejectDto rejectDetails)
        {
            var approvalHistory = new ApprovalHistoryCreateDto()
            {
                ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleCode = ModuleCode.Timeoff,
                EntityStatus = ApprovalStatus.Rejected,
                ActionStatus = ActionStatus.Reject,
                EntityId = id,
                ApproverId = rejectDetails.ApproverId,
                Comment = rejectDetails.StatusUpdate.Comment,
                UserId = rejectDetails.UserId
            };

            var approvalJobProcess = JobFactoryManager<ApprovalHistoryCreateDto>
                .InitializeFactories(_eventBus)
                .GetJobFactory(JobType.RejectTimeoff);
            var job = approvalJobProcess.GetJobInfo();

            _eventBus.Publish(new CreateApprovalHistoryEvent()
            {
                ApprovalHistoryCreate = approvalHistory,
                JobId = job.Id.Value,
                JobType = JobType.RejectTimeoff
            });

            var entityResponse = await GetEntityAsync(id);
            entityResponse.Data.JobSummary = new JobSummaryDto() { Id = job.Id.Value, Type = job.Type };

            return entityResponse;
        }

        public async Task<ServiceCollectionResponse<TimeoffApprovalQueueDto>> SearchApprovalQueueAsync(
            DbRequest<TimeoffsCriteria> request)
        {
            var query = new GetTimeoffsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<TimeoffApprovalQueueDto>(error);
            }

            var timeoffsQueue = Mapper.Map<List<TimeoffApprovalQueueDto>>(response.Result);
            return ResponseCollection(timeoffsQueue, response.TotalCount);
        }

        public async Task<ServiceCollectionResponse<TimeoffReportResponseDto>> GetTimeoffReportsAsync(
            DbRequest<TimeoffsCriteria> request)
        {
            request.Criteria.SortTimeoff = true;
            //request.Criteria.Statuses = new[] {
            //    ApprovalStatus.Submitted,
            //    ApprovalStatus.WaitingForApproval,
            //    ApprovalStatus.Approved
            //};
            var queryRequest = new GetTimeoffsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();

            if (queryResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<TimeoffReportResponseDto>(error);
            }

            var timeoffReport = Mapper.Map<List<TimeoffReportResponseDto>>(queryResult.Result);
            return ResponseCollection(timeoffReport, queryResult.TotalCount);
        }

        private async Task<bool> CheckTimeoffDateOverlap(Instant dateFrom, Instant dateTo, IEnumerable<Guid> IdsToAvoid)
        {
            var request = new DbRequest<TimeoffsCriteria>(new TimeoffsCriteria()
            {
                UserId = UserContext.GetInstance().UserId,
                MinimumDate = dateFrom,
                MaximumDate = dateTo,
                Ids = IdsToAvoid
            });
            var queryRequest = new GetTimeoffsQuery(DbContext, request);
            var queryResponse = await queryRequest.ExecuteQueryAsync();
            if (queryResponse.Failed)
                throw new Exception(CoreResource.DatabaseIssue);

            var isOverlap = !queryResponse.Failed && !queryResponse.Result.IsNullOrEmpty();
            return isOverlap;
        }
    }
}

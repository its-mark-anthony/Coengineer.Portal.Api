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
            TimeoffCreateDto createEntity)
        {
            var isDateOverlap = await CheckTimeoffDateOverlap(Guid.NewGuid(), createEntity.DateFrom, createEntity.DateTo);
            if (isDateOverlap)
            {
                return ResponseUnprocessableEntities<TimeoffDetailsDto>(
                    Resource.GetString(CoreResource.UnprocessableEntityError));
            }

            var payloads = new List<Timeoff>();
            var betweenDates = NodatimeUtility.GetDatesInBetween(createEntity.DateFrom, createEntity.DateTo);
            foreach (var date in betweenDates)
            {
                var payload = PreProcessPayload(Mapper.Map<Timeoff>(createEntity));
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
                    Status = ApprovalStatus.Submitted,
                    EntityId = createdEntity.Id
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
            timeoff = PreProcessPayload(timeoff);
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
                Status = ApprovalStatus.Submitted,
                EntityId = timeoff.Id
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
                return ResponseUnprocessableEntity<TimeoffDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));

            var timeoff = queryResult.Result.FirstOrDefault();
            timeoff.Status = ApprovalStatus.Cancelled;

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
                Status = ApprovalStatus.Cancelled,
                EntityId = timeoff.Id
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
            var request = new DbRequest<TimeoffsCriteria>(new TimeoffsCriteria()
            {
                Id = id,
                Statuses = new List<ApprovalStatus>() { ApprovalStatus.WaitingForApproval }
            });
            var query = new GetTimeoffsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }
            if (response.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<TimeoffDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            var timeoff = response.Result.FirstOrDefault();
            if (timeoff.Status != ApprovalStatus.WaitingForApproval)
                return ResponseUnprocessableEntity<TimeoffDetailsDto>(
                    Resource.GetString(TimeoffResource.TimeoffApprovalError, timeoff.Status));

            if (timeoff.ApprovalSequenceNumber >= approveDetails.FinalApprovalSequence)
            {
                timeoff.Status = ApprovalStatus.Approved;
                timeoff.ApprovalSequenceNumber = approveDetails.FinalApprovalSequence;
            }
            else
            {
                timeoff.Status = ApprovalStatus.WaitingForApproval;
                timeoff.ApprovalSequenceNumber += 1;
            }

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
                Status = ApprovalStatus.Approved,
                EntityId = id,
                ApproverId = approveDetails.ApproverId,
                Comment = approveDetails.StatusUpdate.Comment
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
            var request = new DbRequest<TimeoffsCriteria>(new TimeoffsCriteria()
            {
                Id = id,
                Statuses = new List<ApprovalStatus>() { ApprovalStatus.WaitingForApproval }
            });
            var query = new GetTimeoffsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }
            if (response.Result.IsNullOrEmpty())
                return ResponseEntity(Mapper.Map<TimeoffDetailsDto>(response.Result));

            var timeoff = response.Result.FirstOrDefault();
            if (timeoff.Status != ApprovalStatus.WaitingForApproval)
                return ResponseUnprocessableEntity<TimeoffDetailsDto>(
                    Resource.GetString(TimeoffResource.TimeoffRejectError, timeoff.Status));

            timeoff.Status = ApprovalStatus.Rejected;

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
                Status = ApprovalStatus.Rejected,
                EntityId = id,
                ApproverId = rejectDetails.ApproverId,
                Comment = rejectDetails.StatusUpdate.Comment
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

        public async Task<ServiceCollectionResponse<TimeoffApprovalQueueDto>> GetApprovalQueueSummaryAsync(
            DbRequest<TimeoffsCriteria> request,
            ApprovalPathSummaryListDto payload)
        {
            request.Criteria.UserIds = payload.ApprovalPathSummaries.SelectMany(summary => summary.UserIds);
            request.Criteria.SortTimeoff = true;
            request.Criteria.Statuses = new List<ApprovalStatus>() { ApprovalStatus.WaitingForApproval };

            var query = new GetTimeoffApprovalQuery(DbContext, request, payload);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<TimeoffApprovalQueueDto>(error);
            }

            var timeoffs = response.Result;
            if (timeoffs.IsNullOrEmpty())
                return ResponseEmptyCollection<TimeoffApprovalQueueDto>();

            var queues = UpdateTimeoffApprovalInfo<TimeoffApprovalQueueDto>(timeoffs, payload);
            return ResponseCollection(queues.ToList(), response.TotalCount);
        }

        public async Task<ServiceCollectionResponse<TimeoffApprovalQueueDto>> GetApprovalQueueAsync(
            DbRequest<TimeoffsCriteria> request,
            ApprovalPathSummaryListDto payload)
        {
            request.Criteria.UserIds = payload.ApprovalPathSummaries.SelectMany(summary => summary.UserIds);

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

            var timeoffs = response.Result;
            if (timeoffs.IsNullOrEmpty())
                return ResponseEmptyCollection<TimeoffApprovalQueueDto>();

            var queues = UpdateTimeoffApprovalInfo<TimeoffApprovalQueueDto>(timeoffs, payload);
            return ResponseCollection(queues.ToList(), response.TotalCount);
        }

        public async Task<ServiceEntityResponse<TimeoffStatisticsDto>> GetApprovalStatisticsAsync(
            ApprovalPathSummaryListDto pathSummaryList)
        {
            var statistics = new TimeoffStatisticsDto();
            var request = new DbRequest<TimeoffsCriteria>(new TimeoffsCriteria() {
                Statuses = new List<ApprovalStatus>() { ApprovalStatus.WaitingForApproval }
            });
            var myPending = await GetApprovalQueueSummaryAsync(request, pathSummaryList);
            statistics.Pendings = myPending.TotalCount;

            var allPending = await GetApprovalQueueAsync(request, pathSummaryList);
            statistics.PendingOthers = allPending.Data
                .Count(allPendingTimeoff => 
                    !myPending.Data.Any(myPendingTimeoff => myPendingTimeoff.Id == allPendingTimeoff.Id));

            return ResponseEntity(statistics);
        }

        public async Task<ServiceCollectionResponse<TimeoffReportResponseDto>> GetTimeoffReportsAsync(
            DbRequest<TimeoffsCriteria> request)
        {
            request.Criteria.SortTimeoff = true;
            request.Criteria.Statuses = new[] {
                ApprovalStatus.Submitted,
                ApprovalStatus.WaitingForApproval,
                ApprovalStatus.Approved
            };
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

        private Timeoff PreProcessPayload(Timeoff timeoff)
        {
            timeoff.Status = ApprovalStatus.WaitingForApproval;
            timeoff.ApprovalSequenceNumber = 1;

            return timeoff;
        }

        private async Task<bool> CheckTimeoffDateOverlap(Guid id, Instant dateFrom, Instant dateTo)
        {
            var request = new DbRequest<TimeoffsCriteria>(new TimeoffsCriteria()
            {
                NotId = id,
                UserId = UserContext.GetInstance().UserId,
                MinimumDate = dateFrom,
                MaximumDate = dateTo,
                Statuses = new List<ApprovalStatus>()
                {
                    ApprovalStatus.Submitted,
                    ApprovalStatus.WaitingForApproval,
                    ApprovalStatus.Approved
                }
            });
            var queryRequest = new GetTimeoffsQuery(DbContext, request);
            var queryResponse = await queryRequest.ExecuteQueryAsync();
            if (queryResponse.Failed)
                throw new Exception(CoreResource.DatabaseIssue);

            var isOverlap = !queryResponse.Failed && !queryResponse.Result.IsNullOrEmpty();
            return isOverlap;
        }

        private IEnumerable<TEntity> UpdateTimeoffApprovalInfo<TEntity>(
            IEnumerable<Timeoff> timeoffs,
            ApprovalPathSummaryListDto approvalPathSummaries)
                where TEntity : IApprovable, IApprovalDto, new()
        {
            var entityList = new List<TEntity>();

            foreach (var timeoff in timeoffs)
            {
                var timeoffEntity = Mapper.Map<TEntity>(timeoff);

                timeoffEntity.PendingApprover = approvalPathSummaries.ApprovalPathSummaries
                    .FirstOrDefault(pathSummary =>
                        pathSummary.UserIds
                            .Contains(timeoff.UserId)).ApprovalOrderNumber == timeoff.ApprovalSequenceNumber ?
                                PendingApproverType.Mine : PendingApproverType.Unknown;

                var nextApprover = ApprovalUtility.GetNextApprover(
                    timeoff.ApprovalSequenceNumber,
                    timeoff.UserId,
                    approvalPathSummaries.ApprovalPathSummaries);
                if (nextApprover != null)
                {
                    timeoffEntity.NextApproverId = nextApprover.User.Id;
                    timeoffEntity.NextApprover = nextApprover.User.FullName;
                }

                entityList.Add(timeoffEntity);
            }

            return entityList;
        }
    }
}

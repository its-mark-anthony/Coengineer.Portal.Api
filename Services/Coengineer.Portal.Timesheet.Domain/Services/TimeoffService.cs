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

        public async Task<Response<TimeoffDetailsDto>> GetTimeOffAsync(Guid id)
        {
            var request = new Request<TimeoffsCriteria>(new TimeoffsCriteria() { Id = id });
            var queryRequest = new GetTimeoffsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<TimeoffDetailsDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<TimeoffDetailsDto>(queryResult.Data.FirstOrDefault());
            return Response<TimeoffDetailsDto>.Success(mappedEntity);
        }

        public async Task<Response<List<TimeoffDto>>> GetTimeOffsAsync(
            Request<TimeoffsCriteria> request)
        {
            request.Criteria.SortTimeoff = true;
            var queryRequest = new GetTimeoffsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();

            if (queryResult.Failed)
            {
                var error = new Error() {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<List<TimeoffDto>>.BadRequestError(error);
            }

            var mappedEntities = Mapper.Map<List<TimeoffDto>>(queryResult.Data);
            return Response<List<TimeoffDto>>.Success(mappedEntities, queryResult.TotalCount);
        }

        public async Task<Response<List<TimeoffDetailsDto>>> CreateTimeOffRangeAsync(
            TimeoffCreateDetailsDto createEntity)
        {
            var isDateOverlap = await CheckTimeoffDateOverlap(
                createEntity.DateFrom,
                createEntity.DateTo,
                createEntity.Ids);
            if (isDateOverlap)
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.UnprocessableEntityError)
                };
                return Response<List<TimeoffDetailsDto>>.UnprocessableEntityError(error);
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
                var error = new Error() {
                    Code = ErrorCode.DatabaseError,
                    Message = createResult.ErrorMessage
                };
                return Response<List<TimeoffDetailsDto>>.BadRequestError(error);
            }

            var createdEntities = Mapper.Map<List<TimeoffDetailsDto>>(createResult.Data);
            foreach (var createdEntity in createdEntities)
            {
                var approvalHistory = new ApprovalHistoryCreateDto()
                {
                    ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                    ModuleCode = ModuleCode.Timeoff,
                    ActionStatus = ApprovalAction.Submit,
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
                    ApprovalHistoryCreates = new[] { approvalHistory },
                    JobId = job.Id.Value,
                    JobType = JobType.CreateTimeoff,
                    JobReferenceObject = createEntity.ReferenceObject
                });

                createdEntity.JobSummary = new JobSummaryDto() { Id = job.Id.Value, Type = job.Type };
            }

            return Response<List<TimeoffDetailsDto>>.Success(createdEntities, createResult.TotalCount);
        }

        public async Task<Response<TimeoffDetailsDto>> UpdateTimeOffAsync(
            Guid id,
            TimeoffUpdateDto updateEntity)
        {
            var request = new Request<TimeoffsCriteria>(new TimeoffsCriteria() { Id = id });
            var queryRequest = new GetTimeoffsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<TimeoffDetailsDto>.BadRequestError(error);
            }
            if (queryResult.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.EntityNotFound, id)
                };
                return Response<TimeoffDetailsDto>.UnprocessableEntityError(error);
            }

            var timeoff = queryResult.Data.FirstOrDefault();
            Mapper.Map(updateEntity, timeoff);

            var updateRequest = new UpdateEntitiesCommand<Timeoff>(DbContext, timeoff);
            var updateResult = await updateRequest.ExecuteAsync();

            if (updateResult.Failed)
            {
                var error = new Error() {
                    Code = ErrorCode.DatabaseError,
                    Message = updateResult.ErrorMessage
                };
                return Response<TimeoffDetailsDto>.BadRequestError(error);
            }

            var approvalHistory = new ApprovalHistoryCreateDto()
            {
                ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleCode = ModuleCode.Timeoff,
                EntityStatus = ApprovalStatus.WaitingForApproval,
                ActionStatus = ApprovalAction.Submit,
                EntityId = timeoff.Id,
                UserId = timeoff.UserId
            };

            var approvalJobProcess = JobFactoryManager<ApprovalHistoryCreateDto>
                .InitializeFactories(_eventBus)
                .GetJobFactory(JobType.UpdateTimeoff);
            var job = approvalJobProcess.GetJobInfo();

            _eventBus.Publish(new CreateApprovalHistoryEvent()
            {
                ApprovalHistoryCreates = new[] { approvalHistory },
                JobId = job.Id.Value,
                JobType = JobType.UpdateTimeoff,
                JobReferenceObject = updateEntity.ReferenceObject
            });

            var entityResponse = await GetTimeOffAsync(id);
            entityResponse.Data.JobSummary = new JobSummaryDto() { Id = job.Id.Value, Type = job.Type };

            return entityResponse;
        }

        public async Task<Response<TimeoffDetailsDto>> DeleteTimeOffAsync(Guid id)
        {
            var request = new Request<TimeoffsCriteria>(new TimeoffsCriteria() { Id = id });
            var queryRequest = new GetTimeoffsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<TimeoffDetailsDto>.BadRequestError(error);
            }
            if (queryResult.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.EntityNotFound, id)
                };
                return Response<TimeoffDetailsDto>.UnprocessableEntityError(error);
            }

            var timeoff = queryResult.Data.FirstOrDefault();
            var deleteRequest = new DeleteEntitiesCommand<Timeoff>(DbContext, timeoff);
            var deleteResult = await deleteRequest.ExecuteAsync();

            if (deleteResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = deleteResult.ErrorMessage
                };
                return Response<TimeoffDetailsDto>.BadRequestError(error);
            }

            var mappedEntiy = Mapper.Map<TimeoffDetailsDto>(deleteResult.Data);
            return Response<TimeoffDetailsDto>.Success(mappedEntiy);
        }

        public async Task<Response<TimeoffDetailsDto>> CancelTimeoffAsync(Guid id, JobReferenceDto jobReference)
        {
            var approvalHistory = new ApprovalHistoryCreateDto()
            {
                ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleCode = ModuleCode.Timeoff,
                EntityStatus = ApprovalStatus.Cancelled,
                ActionStatus = ApprovalAction.Cancel,
                EntityId = id,
                UserId = UserContext.GetInstance().UserId
            };

            var approvalJobProcess = JobFactoryManager<ApprovalHistoryCreateDto>
                .InitializeFactories(_eventBus)
                .GetJobFactory(JobType.CancelTimeoff);
            var job = approvalJobProcess.GetJobInfo();

            _eventBus.Publish(new CreateApprovalHistoryEvent()
            {
                ApprovalHistoryCreates = new[] { approvalHistory },
                JobId = job.Id.Value,
                JobType = JobType.CancelTimeoff,
                JobReferenceObject = jobReference
            });

            var entityResponse = await GetTimeOffAsync(id);
            entityResponse.Data.JobSummary = new JobSummaryDto() { Id = job.Id.Value, Type = job.Type };

            return entityResponse;
        }

        public async Task<Response<TimeoffDetailsDto>> ApproveTimeoffAsync(Guid id, TimeoffApproveDto approveDetails)
        {
            var approvalHistory = new ApprovalHistoryCreateDto()
            {
                ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleCode = ModuleCode.Timeoff,
                EntityStatus = approveDetails.ApprovalStatus,
                ActionStatus = ApprovalAction.Approve,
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
                ApprovalHistoryCreates = new[] { approvalHistory },
                JobId = job.Id.Value,
                JobType = JobType.ApproveTimeoff,
                JobReferenceObject = approveDetails.StatusUpdate.ReferenceObject
            });

            var entityResponse = await GetTimeOffAsync(id);
            entityResponse.Data.JobSummary = new JobSummaryDto() { Id = job.Id.Value, Type = job.Type };

            return entityResponse;
        }

        public async Task<Response<List<TimeoffDetailsDto>>> ApproveBulkTimeoffAsync(TimeoffBulkApproveDto bulkApproveDetails)
        {
            var histories = new List<ApprovalHistoryCreateDto>();
            foreach (var timeofApprovalDetails in bulkApproveDetails.TimeoffApproves)
            {
                histories.Add( new ApprovalHistoryCreateDto()
                {
                    ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                    ModuleCode = ModuleCode.Timeoff,
                    EntityStatus = timeofApprovalDetails.ApprovalStatus,
                    ActionStatus = ApprovalAction.Approve,
                    EntityId = timeofApprovalDetails.Id,
                    ApproverId = bulkApproveDetails.ApproverId,
                    Comment = bulkApproveDetails.Comment,
                    UserId = timeofApprovalDetails.UserId
                });
            }

            var approvalJobProcess = JobFactoryManager<ApprovalHistoryCreateDto>
                .InitializeFactories(_eventBus)
                .GetJobFactory(JobType.ApproveTimeoff);
            var job = approvalJobProcess.GetJobInfo();

            _eventBus.Publish(new CreateApprovalHistoryEvent()
            {
                ApprovalHistoryCreates = histories,
                JobId = job.Id.Value,
                JobType = JobType.ApproveTimeoff,
                JobReferenceObject = bulkApproveDetails.ReferenceObject
            });

            var getQuery = new GetTimeoffsQuery(DbContext, new Request<TimeoffsCriteria>(new TimeoffsCriteria() {
                Ids = bulkApproveDetails.TimeoffApproves
                    .Select(timeoff => timeoff.Id).Distinct()
            }));
            var getResponse = await getQuery.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                };
                return Response<List<TimeoffDetailsDto>>.BadRequestError(error);
            }

            var entities = Mapper.Map<List<TimeoffDetailsDto>>(getResponse.Data);
            entities.ForEach(entity => entity.JobSummary = new JobSummaryDto() { Id = job.Id.Value, Type = job.Type });

            return Response<List<TimeoffDetailsDto>>.Success(entities);
        }

        public async Task<Response<TimeoffDetailsDto>> RejectTimeoffAsync(Guid id, TimeoffRejectDto rejectDetails)
        {
            var approvalHistory = new ApprovalHistoryCreateDto()
            {
                ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleCode = ModuleCode.Timeoff,
                EntityStatus = ApprovalStatus.Rejected,
                ActionStatus = ApprovalAction.Reject,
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
                ApprovalHistoryCreates = new[] { approvalHistory },
                JobId = job.Id.Value,
                JobType = JobType.RejectTimeoff,
                JobReferenceObject = rejectDetails.StatusUpdate.ReferenceObject
            });

            var entityResponse = await GetTimeOffAsync(id);
            entityResponse.Data.JobSummary = new JobSummaryDto() { Id = job.Id.Value, Type = job.Type };

            return entityResponse;
        }

        public async Task<Response<List<TimeoffDetailsDto>>> RejectBulkTimeoffAsync(TimeoffBulkRejectDto bulkRejectDetails)
        {
            var histories = new List<ApprovalHistoryCreateDto>();
            foreach (var timeofRejectDetails in bulkRejectDetails.TimeoffRejects)
            {
                histories.Add(new ApprovalHistoryCreateDto()
                {
                    ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                    ModuleCode = ModuleCode.Timeoff,
                    EntityStatus = ApprovalStatus.Rejected,
                    ActionStatus = ApprovalAction.Reject,
                    EntityId = timeofRejectDetails.Id,
                    ApproverId = bulkRejectDetails.ApproverId,
                    Comment = bulkRejectDetails.Comment,
                    UserId = timeofRejectDetails.UserId
                });
            }

            var rejectJobProcess = JobFactoryManager<ApprovalHistoryCreateDto>
                .InitializeFactories(_eventBus)
                .GetJobFactory(JobType.RejectTimeoff);

            var job = rejectJobProcess.GetJobInfo();
            _eventBus.Publish(new CreateApprovalHistoryEvent()
            {
                ApprovalHistoryCreates = histories,
                JobId = job.Id.Value,
                JobType = JobType.RejectTimeoff,
                JobReferenceObject = bulkRejectDetails.ReferenceObject
            });

            var getQuery = new GetTimeoffsQuery(DbContext, new Request<TimeoffsCriteria>(new TimeoffsCriteria()
            {
                Ids = bulkRejectDetails.TimeoffRejects
                    .Select(timeoff => timeoff.Id).Distinct()
            }));
            var getResponse = await getQuery.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                };
                return Response<List<TimeoffDetailsDto>>.BadRequestError(error);
            }

            var entities = Mapper.Map<List<TimeoffDetailsDto>>(getResponse.Data);
            entities.ForEach(entity => entity.JobSummary = new JobSummaryDto() { Id = job.Id.Value, Type = job.Type });

            return Response<List<TimeoffDetailsDto>>.Success(entities);
        }

        public async Task<Response<List<TimeoffApprovalQueueDto>>> SearchApprovalQueueAsync(
            Request<TimeoffsCriteria> request)
        {
            var query = new GetTimeoffsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error() {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<List<TimeoffApprovalQueueDto>>.BadRequestError(error);
            }

            var timeoffsQueue = Mapper.Map<List<TimeoffApprovalQueueDto>>(response.Data);
            return Response<List<TimeoffApprovalQueueDto>>.Success(timeoffsQueue, response.TotalCount);
        }

        public async Task<Response<List<TimeoffReportResponseDto>>> GetTimeoffReportsAsync(
            Request<TimeoffsCriteria> request)
        {
            request.Criteria.SortTimeoff = true;
            var queryRequest = new GetTimeoffsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();

            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<List<TimeoffReportResponseDto>>.BadRequestError(error);
            }

            var timeoffReport = Mapper.Map<List<TimeoffReportResponseDto>>(queryResult.Data);
            return Response<List<TimeoffReportResponseDto>>.Success(timeoffReport, queryResult.TotalCount);
        }

        private async Task<bool> CheckTimeoffDateOverlap(Instant dateFrom, Instant dateTo, IEnumerable<Guid> IdsToAvoid)
        {
            var request = new Request<TimeoffsCriteria>(new TimeoffsCriteria()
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

            var isOverlap = !queryResponse.Failed && !queryResponse.Data.IsNullOrEmpty();
            return isOverlap;
        }
    }
}

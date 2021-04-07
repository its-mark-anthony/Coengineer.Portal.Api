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
    public class TimesheetService : EntityServiceBase<TimesheetDbContext>, ITimesheetService
    {
        private readonly IEventBus _eventBus;
        private readonly ITimeoffService _timeoffService;

        public TimesheetService(
            TimesheetDbContext context,
            IMapper mapper,
            IEventBus eventBus,
            ITimeoffService timeoffService) : base(context, mapper)

        {
            _eventBus = eventBus;
            _timeoffService = timeoffService;
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> GetEntityAsync(Guid id)
        {
            var request = new DbRequest<TimesheetsCriteria>() { Criteria = new TimesheetsCriteria() { Id = id } };
            request.Criteria.IncludeSortChildren(true, true);

            var query = new GetTimesheetsQuery(DbContext, request);
            var result = await query.ExecuteQueryAsync();
            if (result.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = result.ErrorMessage
                };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }

            return ResponseEntity(Mapper.Map<TimesheetDetailsDto>(result.Result.FirstOrDefault()));
        }

        public async Task<ServiceCollectionResponse<TimesheetDto>> GetEntitiesAsync(
            DbRequest<TimesheetsCriteria> request)
        {
            request.Criteria.SortTimesheet = true;
            request.Criteria.IncludeSortChildren(true, false);

            var queryRequest = new GetTimesheetsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();

            if (queryResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return ResponseCollectionError<TimesheetDto>(error);
            }

            return ResponseCollection(Mapper.Map<List<TimesheetDto>>(queryResult.Result), queryResult.TotalCount);
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> SaveTimesheetAsync(TimesheetSaveDto payload)
        {
            var validationErrors = ValidateProperties(payload);
            if (!validationErrors.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<TimesheetDetailsDto>(
                    Resource.GetString(CoreResource.UnprocessableEntityError));
            }

            var responseId = Guid.Empty;
            var timesheet = new DataLayer.Timesheet();

            if (payload.Id.HasValue && !Equals(payload.Id, Guid.Empty))
            {
                var request = new DbRequest<TimesheetsCriteria>()
                {
                    Criteria = new TimesheetsCriteria() { Id = payload.Id.Value }
                };
                request.Criteria.IncludeSortChildren(true, false);

                var query = new GetTimesheetsQuery(DbContext, request);
                var result = await query.ExecuteQueryAsync();
                if (result.Failed)
                    return null;

                timesheet = result.Result.FirstOrDefault();
                timesheet.TimesheetDailies = timesheet.TimesheetDailies.Select(daily =>
                {
                    daily.TimesheetEntries = daily.TimesheetEntries.ToList();
                    return daily;
                }).ToList();
            }

            var payloadEntries = payload.TimesheetDailies
                .Select(daily => daily.TimesheetEntries)
                .SelectMany(entry => entry)
                .ToList();
            var dailyForDeletion = timesheet.TimesheetDailies?
                .Where(daily => !payload.TimesheetDailies.Any(payloadDaily => payloadDaily.Id == daily.Id))
                .ToList();
            var entryForDeletion = timesheet.TimesheetDailies?
                .Select(daily => daily.TimesheetEntries)
                .SelectMany(entry => entry)
                .Where(entry => !payloadEntries.Any(payloadEntry => payloadEntry.Id == entry.Id))
                .ToList();

            timesheet = MapTimesheet(payload, timesheet);
            timesheet.DateFrom = timesheet.TimesheetDailies
                .OrderBy(daily => daily.DateEntry)
                .Select(daily => daily.DateEntry)
                .FirstOrDefault();
            timesheet.DateTo = timesheet.TimesheetDailies
                .OrderByDescending(daily => daily.DateEntry)
                .Select(daily => daily.DateEntry)
                .FirstOrDefault();

            if (timesheet.Id != Guid.Empty)
            {
                var updateRequest = new UpdateEntitiesCommand<DataLayer.Timesheet>(DbContext, timesheet);
                var updateResult = await updateRequest.ExecuteAsync();
                if (updateResult.Failed)
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(TimesheetResource.TimesheetUpdateError)
                    };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }
                responseId = updateResult.Result.FirstOrDefault().Id;
            }
            else
            {
                var createRequest = new CreateEntitiesCommand<DataLayer.Timesheet>(DbContext, timesheet);
                var createResult = await createRequest.ExecuteAsync();
                if (createResult.Failed)
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(TimesheetResource.TimesheetCreationError)
                    };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }
                responseId = createResult.Result.FirstOrDefault().Id;
            }

            if (!entryForDeletion.IsNullOrEmpty())
            {
                var command = new DeleteEntitiesCommand<TimesheetEntry>(DbContext, entryForDeletion.ToArray());
                var deleteResponse = await command.ExecuteAsync();
                if (deleteResponse.Failed)
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = deleteResponse.ErrorMessage
                    };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }
            }

            if (!dailyForDeletion.IsNullOrEmpty())
            {
                var command = new DeleteEntitiesCommand<TimesheetDaily>(DbContext, dailyForDeletion.ToArray());
                var deleteResponse = await command.ExecuteAsync();
                if (deleteResponse.Failed)
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = deleteResponse.ErrorMessage
                    };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }
            }

            return await GetEntityAsync(responseId);
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> SubmitTimesheetAsync(
            Guid id,
            TimesheetStatusUpdateDto submitPayload)
        {
            var request = new DbRequest<TimesheetsCriteria>() { Criteria = new TimesheetsCriteria() { Id = id } };
            var queryRequest = new GetTimesheetsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();

            if (queryResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }

            if (queryResult.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<TimesheetDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            var timesheet = queryResult.Result.FirstOrDefault();
            if (timesheet.Status != ApprovalStatus.NotSubmitted &&
                timesheet.Status != ApprovalStatus.Reopened)
            {
                return ResponseUnprocessableEntity<TimesheetDetailsDto>(
                    Resource.GetString(TimesheetResource.SubmitUnopenedError, timesheet.Status));
            }

            timesheet.Status = ApprovalStatus.WaitingForApproval;
            timesheet.ApprovalSequenceNumber = 1;
            var updateRequest = new UpdateEntitiesCommand<DataLayer.Timesheet>(DbContext, timesheet);
            var updateResult = await updateRequest.ExecuteAsync();
            if (updateResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(TimesheetResource.TimesheetUpdateError)
                };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }

            var approvalHistory = new ApprovalHistoryCreateDto()
            {
                ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleCode = ModuleCode.Timesheet,
                Status = ApprovalStatus.Submitted,
                EntityId = id
            };

            var approvalJobProcess = JobFactoryManager<ApprovalHistoryCreateDto>
                .InitializeFactories(_eventBus)
                .GetJobFactory(JobType.SubmitTimesheet);
            var job = approvalJobProcess.GetJobInfo();

            _eventBus.Publish(new CreateApprovalHistoryEvent()
            {
                ApprovalHistoryCreate = approvalHistory,
                JobId = job.Id.Value,
                JobType = JobType.SubmitTimesheet
            });

            var entityResponse = await GetEntityAsync(id);
            entityResponse.Data.JobSummary = new JobSummaryDto() { Id = job.Id.Value, Type = job.Type };

            return entityResponse;
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> ReopenTimesheetAsync(
            Guid id,
            TimesheetStatusUpdateDto reopenPayload)
        {
            var request = new DbRequest<TimesheetsCriteria>() { Criteria = new TimesheetsCriteria() { Id = id } };
            var query = new GetTimesheetsQuery(DbContext, request);
            var result = await query.ExecuteQueryAsync();

            if (result.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }

            if (result.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<TimesheetDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            var timesheet = result.Result.FirstOrDefault();
            if (!new[] { ApprovalStatus.Approved, ApprovalStatus.Rejected, ApprovalStatus.WaitingForApproval }
                .Contains(timesheet.Status))
            {
                return ResponseUnprocessableEntity<TimesheetDetailsDto>(
                    Resource.GetString(TimesheetResource.ReopenApprovedError, timesheet.Status));
            }

            timesheet.Status = ApprovalStatus.Reopened;
            timesheet.ApprovalSequenceNumber = 0;
            var updateRequest = new UpdateEntitiesCommand<DataLayer.Timesheet>(DbContext, timesheet);
            var updateResult = await updateRequest.ExecuteAsync();
            if (updateResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(TimesheetResource.TimesheetUpdateError)
                };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }

            var approvalHistory = new ApprovalHistoryCreateDto()
            {
                ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleCode = ModuleCode.Timesheet,
                Status = ApprovalStatus.Reopened,
                EntityId = id
            };

            var approvalJobProcess = JobFactoryManager<ApprovalHistoryCreateDto>
                .InitializeFactories(_eventBus)
                .GetJobFactory(JobType.ReOpenTimesheet);
            var job = approvalJobProcess.GetJobInfo();

            _eventBus.Publish(new CreateApprovalHistoryEvent()
            {
                ApprovalHistoryCreate = approvalHistory,
                JobId = job.Id.Value,
                JobType = JobType.ReOpenTimesheet
            });

            var entityResponse = await GetEntityAsync(id);
            entityResponse.Data.JobSummary = new JobSummaryDto() { Id = job.Id.Value, Type = job.Type };

            return entityResponse;
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> ApproveTimesheetAsync(
            Guid id,
            TimesheetApproveDto approvePayload)
        {
            var request = new DbRequest<TimesheetsCriteria>(new TimesheetsCriteria()
            {
                Id = id,
                Statuses = new List<ApprovalStatus>() { ApprovalStatus.WaitingForApproval }
            });
            var query = new GetTimesheetsQuery(DbContext, request);
            var result = await query.ExecuteQueryAsync();
            if (result.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }

            if (result.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<TimesheetDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            var timesheet = result.Result.FirstOrDefault();
            if (timesheet.Status != ApprovalStatus.WaitingForApproval)
            {
                return ResponseUnprocessableEntity<TimesheetDetailsDto>(
                    Resource.GetString(TimesheetResource.ApproveError, timesheet.Status));
            }

            if (timesheet.ApprovalSequenceNumber >= approvePayload.FinalApprovalSequence)
            {
                timesheet.Status = ApprovalStatus.Approved;
                timesheet.ApprovalSequenceNumber = approvePayload.FinalApprovalSequence;
            }
            else
            {
                timesheet.Status = ApprovalStatus.WaitingForApproval;
                timesheet.ApprovalSequenceNumber += 1;
            }

            var updateRequest = new UpdateEntitiesCommand<DataLayer.Timesheet>(DbContext, timesheet);
            var updateResult = await updateRequest.ExecuteAsync();
            if (updateResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(TimesheetResource.TimesheetUpdateError)
                };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }

            var approvalHistory = new ApprovalHistoryCreateDto()
            {
                ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleCode = ModuleCode.Timesheet,
                Status = ApprovalStatus.Approved,
                EntityId = id,
                ApproverId = approvePayload.ApproverId,
                Comment = approvePayload.StatusUpdate.Comment
            };

            var approvalJobProcess = JobFactoryManager<ApprovalHistoryCreateDto>
                .InitializeFactories(_eventBus)
                .GetJobFactory(JobType.ApproveTimesheet);
            var job = approvalJobProcess.GetJobInfo();

            _eventBus.Publish(new CreateApprovalHistoryEvent()
            {
                ApprovalHistoryCreate = approvalHistory,
                JobId = job.Id.Value,
                JobType = JobType.ApproveTimesheet
            });

            var entityResponse = await GetEntityAsync(id);
            entityResponse.Data.JobSummary = new JobSummaryDto() { Id = job.Id.Value, Type = job.Type };

            return entityResponse;
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> RejectTimesheetAsync(
            Guid id,
            TimesheetRejectDto rejectPayload)
        {
            var request = new DbRequest<TimesheetsCriteria>(new TimesheetsCriteria()
            {
                Id = id,
                Statuses = new List<ApprovalStatus>() { ApprovalStatus.WaitingForApproval }
            });
            var query = new GetTimesheetsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }

            if (response.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<TimesheetDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            var timesheet = response.Result.FirstOrDefault();
            if (timesheet.Status != ApprovalStatus.WaitingForApproval)
            {
                return ResponseUnprocessableEntity<TimesheetDetailsDto>(
                    Resource.GetString(TimesheetResource.RejectError, timesheet.Status));
            }

            timesheet.ApprovalSequenceNumber = 0;
            timesheet.Status = ApprovalStatus.Rejected;
            var updateRequest = new UpdateEntitiesCommand<DataLayer.Timesheet>(DbContext, timesheet);
            var updateResult = await updateRequest.ExecuteAsync();
            if (updateResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(TimesheetResource.TimesheetUpdateError)
                };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }

            var approvalHistory = new ApprovalHistoryCreateDto()
            {
                ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleCode = ModuleCode.Timesheet,
                Status = ApprovalStatus.Rejected,
                EntityId = id,
                ApproverId = rejectPayload.ApproverId,
                Comment = rejectPayload.StatusUpdate.Comment
            };

            var approvalJobProcess = JobFactoryManager<ApprovalHistoryCreateDto>
                .InitializeFactories(_eventBus)
                .GetJobFactory(JobType.RejectTimesheet);
            var job = approvalJobProcess.GetJobInfo();

            _eventBus.Publish(new CreateApprovalHistoryEvent()
            {
                ApprovalHistoryCreate = approvalHistory,
                JobId = job.Id.Value,
                JobType = JobType.RejectTimesheet
            });

            var entityResponse = await GetEntityAsync(id);
            entityResponse.Data.JobSummary = new JobSummaryDto() { Id = job.Id.Value, Type = job.Type };

            return entityResponse;
        }

        public async Task<ServiceCollectionResponse<TimesheetApprovalQueueDto>> GetApprovalQueueSummaryAsync(
            DbRequest<TimesheetsCriteria> request,
            ApprovalPathSummaryListDto payload)
        {
            request.Criteria.UserIds = payload.ApprovalPathSummaries.SelectMany(summary => summary.UserIds);
            request.Criteria.SortTimesheet = true;
            request.Criteria.IncludeSortChildren(true, true);
            request.Criteria.Statuses = new List<ApprovalStatus>() { ApprovalStatus.WaitingForApproval };

            var query = new GetTimesheetApprovalQuery(DbContext, request, payload);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<TimesheetApprovalQueueDto>(error);
            }

            var timesheets = response.Result;
            if (timesheets.IsNullOrEmpty())
                return ResponseEmptyCollection<TimesheetApprovalQueueDto>();

            var queues = await UpdateTimesheetApprovalInfoAsync<TimesheetApprovalQueueDto>(timesheets, payload);
            return ResponseCollection(queues.ToList(), response.TotalCount);
        }

        public async Task<ServiceCollectionResponse<TimesheetApprovalQueueDto>> GetApprovalQueueAsync(
            DbRequest<TimesheetsCriteria> request,
            ApprovalPathSummaryListDto payload)
        {
            request.Criteria.UserIds = payload.ApprovalPathSummaries.SelectMany(summary => summary.UserIds);
            request.Criteria.SortTimesheet = true;
            request.Criteria.IncludeSortChildren(true, true);

            var query = new GetTimesheetsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<TimesheetApprovalQueueDto>(error);
            }

            var timesheets = response.Result;
            if (timesheets.IsNullOrEmpty())
                return ResponseEmptyCollection<TimesheetApprovalQueueDto>();

            var queues = await UpdateTimesheetApprovalInfoAsync<TimesheetApprovalQueueDto>(timesheets, payload, true);
            return ResponseCollection(queues.ToList(), response.TotalCount);
        }

        public async Task<ServiceCollectionResponse<TimesheetOverdueDto>> GetTimesheetOverdueAsync(
            DbRequest<TimesheetsCriteria> request,
            ApprovalPathSummaryListDto payload)
        {
            request.Criteria.UserIds = payload.ApprovalPathSummaries.SelectMany(summary => summary.UserIds);
            request.Criteria.Statuses = CommonUtility.GetUnsubmittedStatuses();
            request.Criteria.IsOverdue = true;
            request.Criteria.SortTimesheet = true;
            request.Criteria.IncludeSortChildren(true, true);

            var query = new GetTimesheetsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<TimesheetOverdueDto>(error);
            }

            var timesheets = response.Result;
            if (timesheets.IsNullOrEmpty())
                return ResponseEmptyCollection<TimesheetOverdueDto>();

            var overdues = await UpdateTimesheetApprovalInfoAsync<TimesheetOverdueDto>(timesheets, payload, true);
            return ResponseCollection(overdues.ToList(), response.TotalCount);
        }

        public async Task<ServiceEntityResponse<TimesheetStatisticsDto>> GetApprovalStatisticsAsync(
            ApprovalPathSummaryListDto pathSummaryList)
        {
            var statistics = new TimesheetStatisticsDto();
            var request = new DbRequest<TimesheetsCriteria>(new TimesheetsCriteria() {
                Statuses = new List<ApprovalStatus>() { ApprovalStatus.WaitingForApproval }
            });
            var myPending = await GetApprovalQueueSummaryAsync(request, pathSummaryList);
            statistics.Pendings = myPending.TotalCount;

            var allPending = await GetApprovalQueueAsync(request, pathSummaryList);
            statistics.PendingOthers = allPending.Data
                .Count(allPendingTimesheet =>
                    !myPending.Data.Any(myPendingTimesheet => myPendingTimesheet.Id == allPendingTimesheet.Id));

            return ResponseEntity(statistics);
        }

        public async Task<ServiceCollectionResponse<TimesheetReportResponseDto>> GetTimesheetReportsAsync(
            DbRequest<TimesheetsCriteria> criteria)
        {
            criteria.Criteria.SortTimesheet = true;
            criteria.Criteria.IncludeSortChildren(true, true);

            var queryRequest = new GetTimesheetReportsQuery(DbContext, criteria);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return ResponseCollectionError<TimesheetReportResponseDto>(error);
            }

            var timesheets = queryResult.Result;
            var timesheetReports = new List<TimesheetReportResponseDto>();
            foreach (var timesheet in timesheets)
            {
                foreach (var daily in timesheet.TimesheetDailies)
                {
                    foreach (var entry in daily.TimesheetEntries)
                    {
                        var timesheetReport = Mapper.Map<TimesheetReportResponseDto>(timesheet);
                        timesheetReport.DateEntry = daily.DateEntry;

                        Mapper.Map(entry, timesheetReport);
                        timesheetReports.Add(timesheetReport);
                    }
                }
            }

            return ResponseCollection(timesheetReports, timesheetReports.Count);
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> GetUserTimesheetByDateAsync(
            string dateString,
            Guid? userId = null)
        {
            var request = new DbRequest<TimesheetsCriteria>(new TimesheetsCriteria()
            {
                WeekStartEntry = NodatimeUtility.ConvertStringToInstant(dateString),
                UserId = userId.HasValue ? userId.Value : UserContext.GetInstance().UserId
            });
            request.Criteria.IncludeSortChildren(true, true);

            var query = new GetTimesheetsQuery(DbContext, request);
            var result = await query.ExecuteQueryAsync();
            if (result.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = result.ErrorMessage
                };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }

            return ResponseEntity(Mapper.Map<TimesheetDetailsDto>(result.Result.FirstOrDefault()));
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> CloneTimesheetAsync(Guid id)
        {
            var request = new DbRequest<TimesheetsCriteria>(new TimesheetsCriteria() { Id = id });
            request.Criteria.IncludeSortChildren(true, true);

            var query = new GetTimesheetsQuery(DbContext, request);
            var getResponse = await query.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                return ResponseEntityError<TimesheetDetailsDto>(new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                });
            }
            if (getResponse.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<TimesheetDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            var timesheet = getResponse.Result.FirstOrDefault();
            var weekRange = NodatimeUtility.GetWeekRangeByDate(Instant.FromDateTimeOffset(DateTimeOffset.UtcNow));
            var dateFromString = NodatimeUtility.ConvertToDateString(weekRange.MinDate.Value);

            var userDailyIds = new List<Guid>();
            var clonedDailies = new List<TimesheetSaveDailyDto>();
            var dailyDates = NodatimeUtility.GetDatesInBetween(weekRange.MinDate.Value, weekRange.MaxDate.Value, true);
            foreach (var date in dailyDates)
            {
                var clonedDaily = new TimesheetSaveDailyDto()
                {
                    DateEntry = date,
                    TimesheetEntries = new List<TimesheetSaveEntryDto>()
                };
                var previousDaily = timesheet.TimesheetDailies
                    .LastOrDefault(daily => daily.DateEntry.InUtc().DayOfWeek == date.InUtc().DayOfWeek
                        && !userDailyIds.Any(dailyId => dailyId == daily.Id));
                if (previousDaily != null)
                {
                    userDailyIds.Add(previousDaily.Id);
                    clonedDaily.TimesheetEntries = previousDaily.TimesheetEntries.Select(entry =>
                        new TimesheetSaveEntryDto()
                        {
                            TimeIn = entry.TimeIn,
                            TimeOut = entry.TimeOut,
                            TaskId = entry.TaskId,
                            Comment = entry.Comment
                        });
                }
                clonedDailies.Add(clonedDaily);
            }

            var weekTimesheet = await GetUserTimesheetByDateAsync(dateFromString);
            var payload = new TimesheetSaveDto();
            if (weekTimesheet.Data != null)
            {
                var oldTimesheet = weekTimesheet.Data;
                var deleteDailiesPayload = Mapper.Map<TimesheetDaily[]>(oldTimesheet.TimesheetDailies);
                var deleteCommand = new DeleteEntitiesCommand<TimesheetDaily>(DbContext, deleteDailiesPayload);
                var deleteResponse = await deleteCommand.ExecuteAsync();
                if (deleteResponse.Failed)
                {
                    return ResponseEntityError<TimesheetDetailsDto>(new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = deleteResponse.ErrorMessage
                    });
                }
                payload = new TimesheetSaveDto() { Id = oldTimesheet.Id, TimesheetDailies = clonedDailies };
            }
            else
            {
                payload = new TimesheetSaveDto() { TimesheetDailies = clonedDailies };
            }

            var createResponse = await SaveTimesheetAsync(payload);
            return createResponse;
        }

        private DataLayer.Timesheet MapTimesheet(TimesheetSaveDto source, DataLayer.Timesheet destination)
        {
            if (!source.Id.HasValue || source.Id == Guid.Empty)
                return Mapper.Map(source, destination);

            // Map existing Timesheet Dailies
            var dailies = source.TimesheetDailies
                .Where(daily => daily.Id.HasValue && daily.Id != Guid.Empty)
                .Select(dailyDto =>
            {
                // Map existing Timesheet Entities
                var daily = destination.TimesheetDailies.FirstOrDefault(loopDaily => loopDaily.Id == dailyDto.Id);
                var entries = dailyDto.TimesheetEntries
                    .Where(entry => entry.Id.HasValue && entry.Id != Guid.Empty)
                    .Select(entryDto =>
                    {
                        var entry = daily.TimesheetEntries.FirstOrDefault(loopEntry => loopEntry.Id == entryDto.Id);
                        Mapper.Map(entryDto, entry);
                        return entry;
                    }).ToList();

                // Map Timesheet Daily - Add Mapped non-existing Timesheet Entities 
                Mapper.Map(dailyDto, daily);
                entries.AddRange(Mapper.Map<List<TimesheetEntry>>(
                    dailyDto.TimesheetEntries.Where(entry => !entry.Id.HasValue || entry.Id == Guid.Empty)));

                // Re-assign Timesheet Entities
                daily.TimesheetEntries = entries;
                return daily;
            }).ToList();

            // Map Timesheet - Add Mapped non-existing Timesheet Dailies
            Mapper.Map(source, destination);
            dailies.AddRange(Mapper.Map<List<TimesheetDaily>>(
                source.TimesheetDailies.Where(daily => !daily.Id.HasValue || daily.Id == Guid.Empty)));

            // Re-assign Timesheet Dailies
            destination.TimesheetDailies = dailies;

            return destination;
        }

        private async Task<IEnumerable<TEntity>> UpdateTimesheetApprovalInfoAsync<TEntity>(
            IEnumerable<DataLayer.Timesheet> timesheets,
            ApprovalPathSummaryListDto approvalPathSummaries,
            bool isAllInfo = false)
                where TEntity : IApprovable, IApprovalDto, new()
        {
            var allowedTimeoffStatus = new[] { ApprovalStatus.Approved, ApprovalStatus.WaitingForApproval };
            var minMaxDates = NodatimeUtility.GetMinMaxFromEntities(timesheets.ToList(),
                nameof(TimesheetDetailsDto.DateFrom),
                nameof(TimesheetDetailsDto.DateTo));

            var timeoffCriteria = new TimeoffsCriteria()
            {
                DateFrom = minMaxDates.MinDate,
                DateTo = minMaxDates.MaxDate,
                UserIds = timesheets.Select(timesheet => timesheet.UserId)
            };

            var timeoffRequest = new DbRequest<TimeoffsCriteria>(timeoffCriteria);
            var timeoffs = await _timeoffService.GetEntitiesAsync(timeoffRequest);
            var entityList = new List<TEntity>();

            foreach (var timesheet in timesheets)
            {
                var timesheetEntity = Mapper.Map<TEntity>(timesheet);
                var timeoffData = timeoffs.Data
                    .Where(timeoff => timeoff.UserId == timesheet.UserId
                        && allowedTimeoffStatus.Contains(timeoff.Status)
                        && (timeoff.DateEntry >= timesheet.DateFrom && timeoff.DateEntry <= timesheet.DateTo));

                timeoffs.Data.Where(timeoff => timeoff.UserId == timesheet.UserId);
                timesheetEntity.TimeoffDuration = timeoffData.Sum(timeoff => timeoff.DurationInHours);
                if (isAllInfo)
                {
                    timesheetEntity.PendingApprover = approvalPathSummaries.ApprovalPathSummaries
                        .FirstOrDefault(pathSummary =>
                            pathSummary.UserIds
                                .Contains(timesheet.UserId)).ApprovalOrderNumber == timesheet.ApprovalSequenceNumber ?
                                    PendingApproverType.Mine : PendingApproverType.Unknown;
                    var nextApprover = ApprovalUtility.GetNextApprover(
                        timesheet.ApprovalSequenceNumber,
                        timesheet.UserId,
                        approvalPathSummaries.ApprovalPathSummaries);
                    if (nextApprover != null)
                    {
                        timesheetEntity.NextApproverId = nextApprover.User.Id;
                        timesheetEntity.NextApprover = nextApprover.User.FullName;
                    }
                }

                entityList.Add(timesheetEntity);
            }

            return entityList;
        }
    }
}

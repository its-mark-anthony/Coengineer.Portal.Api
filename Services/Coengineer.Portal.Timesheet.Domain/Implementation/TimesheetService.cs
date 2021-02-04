using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Timesheet.DataLayer;
using NodaTime;

namespace Coengineer.Portal.Timesheet.Domain
{
    public class TimesheetService : EntityServiceBase<TimesheetDbContext,
        DataLayer.Timesheet,
        TimesheetDto,
        TimesheetDetailsDto,
        TimesheetSaveDto,
        TimesheetSaveDto,
        TimesheetsCriteria>, ITimesheetService
    {
        private readonly IEventBus _eventBus;
        private readonly ITimeoffService _timeoffService;
        private readonly ITimesheetDailyService _timesheetDailyService;
        private readonly ITimesheetEntryService _timesheetEntryService;
        private readonly ITimesheetApprovalHistoryService _timesheetApprovalHistoryService;

        public TimesheetService(
            TimesheetDbContext context,
            IMapper mapper,
            IEventBus eventBus,
            ITimeoffService timeoffService,
            ITimesheetDailyService timesheetDailyService,
            ITimesheetEntryService timesheetEntryService,
            ITimesheetApprovalHistoryService timesheetApprovalHistoryService) : base(context, mapper)

        {
            _eventBus = eventBus;
            _timeoffService = timeoffService;
            _timesheetDailyService = timesheetDailyService;
            _timesheetEntryService = timesheetEntryService;
            _timesheetApprovalHistoryService = timesheetApprovalHistoryService;
        }

        public override async Task<ServiceEntityResponse<TimesheetDetailsDto>> GetEntityAsync(Guid id)
        {
            var request = new DbRequest<TimesheetsCriteria>() {
                Criteria = new TimesheetsCriteria()
                {
                    Id = id,
                    IncludeDaily = true,
                    IncludeEntry = true,
                    IncludeHistory = true,
                    SortDaily = true,
                    SortEntry = true,
                    SortHistory = true
                }
            };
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

        public override async Task<ServiceCollectionResponse<TimesheetDto>> GetEntitiesAsync(
            DbRequest<TimesheetsCriteria> request)
        {
            request.Criteria.IncludeDaily = true;
            request.Criteria.IncludeEntry = true;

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

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetByDateAsync(string dateString)
        {
            var request = new DbRequest<TimesheetsCriteria>(new TimesheetsCriteria() {
                WeekStartEntry = NodatimeUtility.ConvertDateStringToInstant(dateString),
                UserId = UserContext.GetInstance().UserId,
                IncludeDaily = true,
                IncludeEntry = true,
                IncludeHistory = true,
                SortDaily = true,
                SortEntry = true,
                SortHistory = true
            });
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
                    Criteria = new TimesheetsCriteria()
                    {
                        Id = payload.Id.Value,
                        IncludeDaily = true,
                        IncludeEntry = true,
                        IncludeHistory = true
                    }
                };
                var query = new GetTimesheetsQuery(DbContext, request);
                var result = await query.ExecuteQueryAsync();
                if (result.Failed)
                    return null;

                timesheet = result.Result.FirstOrDefault();
                timesheet.TimesheetApprovalHistories = timesheet.TimesheetApprovalHistories.ToList();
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

            // TODO (Elliot): Temporarily removed, will use query to get actual hours
            //var taskDurations = await GetTaskDurationUpdates(timesheet, entryForDeletion);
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

            if (dailyForDeletion != null)
            {
                foreach (var dailyId in dailyForDeletion)
                    await _timesheetDailyService.DeleteEntityAsync(dailyId.Id);
            }

            if (entryForDeletion != null)
            {
                foreach (var entryId in entryForDeletion)
                    await _timesheetEntryService.DeleteEntityAsync(entryId.Id);
            }

            // TODO (Elliot): Temporarily removed, will use query to get actual hours
            //if (!taskDurations.IsNullOrEmpty())
            //{
            //    _eventBus.Publish(new TaskActualHoursUpdateEvent()
            //    {
            //        TaskDurationUpdates = taskDurations
            //    });
            //}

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

            var historyState = await CreateApprovalHistory(id, null, ApprovalStatus.Submitted, submitPayload.Comment);
            if (!historyState.IsSuccessful)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(TimesheetResource.TimesheetApprovalHistoryCreationError)
                };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }

            return await GetEntityAsync(id);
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

            var historyResponse = await CreateApprovalHistory(id, null, ApprovalStatus.Reopened, reopenPayload.Comment);
            if (!historyResponse.IsSuccessful)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(TimesheetResource.TimesheetApprovalHistoryCreationError)
                };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }

            return await GetEntityAsync(id);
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

            timesheet.ApprovalSequenceNumber += 1;
            timesheet.Status = approvePayload.ApproverType == ApproverType.Final
                    ? ApprovalStatus.Approved : ApprovalStatus.WaitingForApproval;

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

            var response = await CreateApprovalHistory(id,
                approvePayload.ApproverId,
                ApprovalStatus.Approved,
                approvePayload.StatusUpdate.Comment);
            if (!response.IsSuccessful)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(TimesheetResource.TimesheetApprovalHistoryCreationError)
                };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }

            return await GetEntityAsync(id);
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

            var historyResponse = await CreateApprovalHistory(
                id,
                rejectPayload.ApproverId,
                ApprovalStatus.Rejected,
                rejectPayload.StatusUpdate.Comment);
            if (!historyResponse.IsSuccessful)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(TimesheetResource.TimesheetApprovalHistoryCreationError)
                };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }

            return await GetEntityAsync(id);
        }

        public async Task<ServiceCollectionResponse<TimesheetApprovalQueueDto>> GetApprovalQueueSummaryAsync(
            DbRequest<TimesheetsCriteria> request,
            ApprovalPathSummaryListDto payload)
        {
            request.Criteria.UserIds = payload.ApprovalPathSummaries.SelectMany(summary => summary.UserIds);

            var query = new GetTimesheetsQuery(DbContext, request, payload);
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

            var queues = await UpdateTimesheetApprovalInfoAsync<TimesheetApprovalQueueDto, TimesheetApprovalHistoryDto>(timesheets, payload);
            return ResponseCollection(queues.ToList(), response.TotalCount);
        }

        private async Task<IEnumerable<TEntity>> UpdateTimesheetApprovalInfoAsync<TEntity, HistoryDto>(
            IEnumerable<DataLayer.Timesheet> timesheets,
            ApprovalPathSummaryListDto approvalPathSummaries,
            bool isAllInfo = false)
                where TEntity : TimesheetDto, IApprovalDto, new()
                where HistoryDto : TimesheetApprovalHistoryDto, IHistoryDto
        {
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

                var userTimeoffs = timeoffs.Data
                    .Where(timeoff => (timeoff.UserId == timesheet.UserId
                        && ((timeoff.DateFrom >= timesheet.DateFrom && timeoff.DateFrom <= timesheet.DateTo)
                        || (timeoff.DateTo >= timesheet.DateFrom && timeoff.DateTo <= timesheet.DateTo))));
                var exactTimeoffs = userTimeoffs
                    .Where(timeoff => (timeoff.DateFrom >= timesheet.DateFrom && timeoff.DateFrom <= timesheet.DateTo)
                        && (timeoff.DateTo >= timesheet.DateFrom && timeoff.DateTo <= timesheet.DateTo));

                var duration = 0m;
                foreach (var userTimeoff in userTimeoffs)
                {
                    if (exactTimeoffs.Contains(userTimeoff))
                    {
                        duration += NodatimeUtility.GetBusinessDays(userTimeoff.DateFrom, userTimeoff.DateTo)
                            * (userTimeoff.Range == DayType.FullDay ? ApiConstants.FullDayHours :
                                userTimeoff.Range == DayType.HalfDay ? ApiConstants.HalfDayHours : 0);
                    }
                    else
                    {
                        duration += NodatimeUtility.GetDateRangeDifference(
                            timesheet.DateFrom, timesheet.DateTo, userTimeoff.DateFrom, userTimeoff.DateTo)
                            * (userTimeoff.Range == DayType.FullDay ? ApiConstants.FullDayHours :
                                userTimeoff.Range == DayType.HalfDay ? ApiConstants.HalfDayHours : 0);
                    }
                }

                timesheetEntity.TimeoffDuration = duration;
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
                        timesheetEntity.NextApproverId = nextApprover.Id;
                        timesheetEntity.NextApprover = nextApprover.Name;
                    }

                    var historyDtos = Mapper.Map<IEnumerable<HistoryDto>>(timesheet.TimesheetApprovalHistories);
                    var lastProcessor = ApprovalUtility.GetLastProcessor(
                        historyDtos,
                        timesheet.UserId,
                        approvalPathSummaries.ApprovalPathSummaries);
                    if (lastProcessor != null)
                    {
                        timesheetEntity.ProcessedById = lastProcessor.Id;
                        timesheetEntity.ProcessedBy = lastProcessor.Name;
                    }
                }

                entityList.Add(timesheetEntity);
            }

            return entityList;
        }

        public async Task<ServiceCollectionResponse<TimesheetApprovalQueueDto>> GetApprovalQueueAsync(
            DbRequest<TimesheetsCriteria> request,
            ApprovalPathSummaryListDto payload)
        {
            request.Criteria.UserIds = payload.ApprovalPathSummaries.SelectMany(summary => summary.UserIds);
            request.Criteria.IncludeDaily = true;
            request.Criteria.IncludeEntry = true;
            request.Criteria.IncludeHistory = true;
            request.Criteria.SortDaily = true;
            request.Criteria.SortEntry = true;
            request.Criteria.SortHistory = true;
            if (payload.Status.HasValue)
                request.Criteria.Statuses = new List<ApprovalStatus>() { payload.Status.Value };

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

            var queues = await UpdateTimesheetApprovalInfoAsync<TimesheetApprovalQueueDto, TimesheetApprovalHistoryDto>(timesheets, payload, true);
            return ResponseCollection(queues.ToList(), response.TotalCount);
        }

        public async Task<ServiceCollectionResponse<TimesheetOverdueDto>> GetTimesheetOverdueAsync(
            DbRequest<TimesheetsCriteria> request,
            ApprovalPathSummaryListDto payload)
        {
            request.Criteria.UserIds = payload.ApprovalPathSummaries.SelectMany(summary => summary.UserIds);

            request.Criteria.IncludeDaily = true;
            request.Criteria.IncludeEntry = true;
            request.Criteria.IncludeHistory = true;
            request.Criteria.SortDaily = true;
            request.Criteria.SortEntry = true;
            request.Criteria.SortHistory = true;
            request.Criteria.Statuses = new List<ApprovalStatus>() {
                ApprovalStatus.None,
                ApprovalStatus.NotSubmitted,
                ApprovalStatus.Reopened,
                ApprovalStatus.Cancelled,
                ApprovalStatus.Rejected
            };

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

            var overdues = await UpdateTimesheetApprovalInfoAsync<TimesheetOverdueDto, TimesheetApprovalHistoryDto>(timesheets, payload, true);
            return ResponseCollection(overdues.ToList(), response.TotalCount);
        }

        public async Task<ServiceEntityResponse<TimesheetStatisticsDto>> GetApprovalStatisticsAsync(
            Guid approverId,
            ApprovalPathSummaryListDto pathSummaryList)
        {
            var request = new DbRequest<TimesheetsCriteria>(new TimesheetsCriteria()
            {
                ApproverId = approverId,
                IncludeHistory = true
            });
            var query = new GetTimesheetsQuery(DbContext, request);
            var result = await query.ExecuteQueryAsync();
            if (result.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = result.ErrorMessage
                };
                return ResponseEntityError<TimesheetStatisticsDto>(error);
            }

            var statistics = new TimesheetStatisticsDto();

            statistics.Approvals = result.Result
                .Count(timesheet => timesheet.TimesheetApprovalHistories
                    .Any(history => history.Status == ApprovalStatus.Approved));

            statistics.Rejections = result.Result
                .Count(timesheet => timesheet.TimesheetApprovalHistories
                    .Any(history => history.Status == ApprovalStatus.Rejected));

            request.Criteria = new TimesheetsCriteria();
            pathSummaryList.Status = ApprovalStatus.WaitingForApproval;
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
            criteria.Criteria.IncludeDaily = true;
            criteria.Criteria.IncludeEntry = true;
            criteria.Criteria.IncludeHistory = true;
            criteria.Criteria.SortDaily = true;
            criteria.Criteria.SortEntry = true;
            criteria.Criteria.SortHistory = true;

            var queryRequest = new GetTimesheetsQuery(DbContext, criteria);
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

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> GetUserTimesheetAsync(
            Guid id,
            Guid userId)
        {
            var request = new DbRequest<TimesheetsCriteria>(new TimesheetsCriteria() { Id = id, UserId = userId });
            var queryRequest = new GetTimesheetsQuery(DbContext, request);
            var queryResponse = await queryRequest.ExecuteQueryAsync();
            if (queryResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResponse.ErrorMessage
                };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }

            var timesheet = Mapper.Map<TimesheetDetailsDto>(queryResponse.Result.FirstOrDefault());
            return ResponseEntity(timesheet);
        }

        private async Task<ServiceEntityResponse<TimesheetApprovalHistoryDto>> CreateApprovalHistory(
            Guid timesheetId,
            Guid? approverId,
            ApprovalStatus status,
            string comment)
        {
            var history = new TimesheetApprovalHistoryCreateDto()
            {
                ApproverId = approverId,
                Comment = comment,
                TimesheetId = timesheetId,
                Status = status,
                ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            };

            return await _timesheetApprovalHistoryService.CreateEntityAsync(history);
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

        private DataLayer.Timesheet LoadChildren(DataLayer.Timesheet timesheet)
        {
            timesheet.TimesheetDailies
                .Select(daily =>
                {
                    daily.TimesheetEntries = daily.TimesheetEntries.ToHashSet();
                    return daily;
                })
                .ToHashSet();

            timesheet.TimesheetApprovalHistories = timesheet.TimesheetApprovalHistories.ToHashSet();

            return timesheet;
        }

        private async Task<IEnumerable<TaskDurationUpdateDto>> GetTaskDurationUpdates(
            DataLayer.Timesheet timesheet,
            IEnumerable<TimesheetEntry> deletedEntries)
        {
            var taskDurations = new List<TaskDurationUpdateDto>();

            var allTimeEntries = timesheet.TimesheetDailies
                .SelectMany(daily => daily.TimesheetEntries);
            var newEntries = allTimeEntries.Where(entry => entry.Id.Equals(Guid.Empty));
            var updatedEntries = allTimeEntries.Where(entry => !entry.Id.Equals(Guid.Empty));

            foreach (var newEntry in newEntries)
            {
                taskDurations.Add(new TaskDurationUpdateDto()
                {
                    Id = newEntry.TaskId,
                    ActualHours = newEntry.TotalHours
                });
            }

            foreach (var updatedEntry in updatedEntries)
            {
                var request = new DbRequest<TimesheetEntriesCriteria>(new TimesheetEntriesCriteria()
                {
                    Id = updatedEntry.Id
                });
                var query = new GetEntriesQuery(DbContext, request);
                var response = await query.ExecuteQueryAsync();
                if (response.Failed)
                    return null;

                if (response.Result.IsNullOrEmpty())
                    continue;

                var entry = response.Result.FirstOrDefault();
                if (!entry.TaskId.Equals(updatedEntry.TaskId))
                {
                    taskDurations.Add(new TaskDurationUpdateDto()
                    {
                        Id = entry.TaskId,
                        ActualHours = entry.TotalHours * -1
                    });

                    taskDurations.Add(new TaskDurationUpdateDto()
                    {
                        Id = updatedEntry.TaskId,
                        ActualHours = entry.TotalHours
                    });
                }
                else
                {
                    taskDurations.Add(new TaskDurationUpdateDto()
                    {
                        Id = entry.TaskId,
                        ActualHours = updatedEntry.TotalHours - entry.TotalHours
                    });
                }
            }

            foreach (var deletedEntry in deletedEntries)
            {
                taskDurations.Add(new TaskDurationUpdateDto()
                {
                    Id = deletedEntry.TaskId,
                    ActualHours = deletedEntry.TotalHours * -1
                });
            }

            taskDurations = taskDurations
                .GroupBy(taskDuration => taskDuration.Id)
                .Select(group => new TaskDurationUpdateDto()
                {
                    Id = group.Key,
                    ActualHours = group.Sum(entry => entry.ActualHours)
                })
                .Where(group => group.ActualHours != 0)
                .ToList();

            return taskDurations;
        }
    }
}

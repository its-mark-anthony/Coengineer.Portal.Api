using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Administration.DataLayer;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.Domain
{
    public class TimesheetService : EntityServiceBase<AdministrationDbContext>, ITimesheetService
    {
        private readonly ITimeoffService _timeoffService;
        private readonly IApprovalService _approvalService;
        private readonly IProjectResourceService _projectResourceService;

        private readonly ITimesheetQuery _query;
        private readonly ITimesheetOverdueQuery _overdueQuery;
        private readonly ITimesheetOverdueSettingQuery _overdueSettingQuery;
        private readonly ITimesheetEntrySaveCommand _saveCommand;
        private readonly ITimesheetStatusMonthQuery _statusMonthQuery;
        private readonly IReportGenerateTimesheetQuery _reportGenerateTimesheetQuery;

        public TimesheetService(
            AdministrationDbContext context,
            IUserContext userContext,
            IMapper mapper,
            ILogger<TimesheetService> logger,

            ITimeoffService timeoffService,
            IApprovalService approvalService,
            IProjectResourceService projectResourceService,

            ITimesheetQuery query,
            ITimesheetOverdueQuery overdueQuery,
            ITimesheetOverdueSettingQuery overdueSettingQuery,
            ITimesheetEntrySaveCommand saveCommand,
            ITimesheetStatusMonthQuery statusMonthQuery,
            IReportGenerateTimesheetQuery reportGenerateTimesheetQuery)
            : base(context, userContext, mapper, logger)
        {
            _timeoffService = timeoffService;
            _approvalService = approvalService;
            _projectResourceService = projectResourceService;

            _query = query;
            _overdueQuery = overdueQuery;
            _overdueSettingQuery = overdueSettingQuery;
            _saveCommand = saveCommand;
            _statusMonthQuery = statusMonthQuery;
            _reportGenerateTimesheetQuery = reportGenerateTimesheetQuery;
        }

        public async Task<Response<List<TimesheetDto>>> GetUserTimesheetsAsync(TimesheetsCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<TimesheetCriteria>(criteria);
                listCriteria.UserId = UserContext.UserId;

                var timesheet = await _query.GetQuery(listCriteria).ToListAsync();
                var totalCount = _query.GetTotalCount();

                return Response<List<TimesheetDto>>.Success(timesheet, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<TimesheetDto>>.BadRequestError(
                    $"Error while retrieving timesheets.");
            }
        }

        public async Task<Response<List<TimesheetDto>>> GetTimesheetsAsync(
            TimesheetsCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<TimesheetCriteria>(criteria);
                var timesheet = await _query.GetQuery(listCriteria).ToListAsync();
                var totalCount = _query.GetTotalCount();

                return Response<List<TimesheetDto>>.Success(timesheet, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<TimesheetDto>>.BadRequestError(
                    $"Error while retrieving timesheets.");
            }
        }

        public async Task<Response<TimesheetDto>> GetTimesheetAsync(Guid id, EntityRetrievalOptionDto option = null)
        {
            try
            {
                var timesheet = await _query.GetQuery(
                    new TimesheetCriteria()
                    { 
                        Id = id,
                        CanEditOthers = UserContext.IsManager(),
                        ShowAllByTenant = option?.ShowAllByTenant ?? false,
                    }).FirstOrDefaultAsync();
                if (timesheet == null)
                {
                    Logger.LogError("Cannot find timesheet with ID: {id}. Please try again.", id);
                    return Response<TimesheetDto>.NotFoundError(
                        $"Timesheet with id {id} is not found.");
                }

                return Response<TimesheetDto>.Success(timesheet);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<TimesheetDto>.BadRequestError(
                    $"Error while retrieving timesheet for date entry: {id}.");
            }
        }

        public async Task<Response<TimesheetDto>> SaveTimesheetAsync(TimesheetSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<TimesheetDto>.UnprocessableEntityError(
                        $"Unable to process provided payload.");

                var response = ValidateTimesheetEntities(payload);
                if (!response.Succeeded)
                    return Response<TimesheetDto>.UnprocessableEntityError(response.Errors.ToArray());

                var commandModel = Mapper.Map<TimesheetSaveCommandModel>(payload);
                await _saveCommand.ExecuteAsync(commandModel);
                var entityResult = _saveCommand.GetResult();

                // Dispatch the creation of approval history
                await _approvalService.DispatchApprovalActionAsync(
                    ApprovalActionRequestDto.CreateDraftRequest(
                        UserContext.UserId,
                        entityResult.Id,
                        EntityType.Timesheet));

                var timesheet = await _query.GetQuery(
                    new TimesheetCriteria() { Id = entityResult.Id })
                .FirstOrDefaultAsync();

                await AssignProjectResource(timesheet);

                return Response<TimesheetDto>.Success(timesheet);
            }
            catch (DatabaseAccessException ex)
            {
                Logger.LogError(ex.ErrorMessage);
                return Response<TimesheetDto>.UnprocessableEntityError(ex.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<TimesheetDto>.BadRequestError(
                    $"Error while saving timesheet.");
            }
        }

        public async Task<Response<List<TimesheetOverdueDto>>> GetOverdueTimesheetAsync(
            TimesheetOverduesCriteriaDto criteria)
        {
            try
            {
                criteria.UserId ??= UserContext.UserId;

                // Get all timesheet
                var timesheetOverdueSummary = await Task.Run(() => _overdueQuery
                    .SkipPagination()
                    .SkipCount()
                    .GetQuery(new TimesheetOverdueCriteria
                {
                    UserId = criteria.UserId,
                    DateFrom = criteria.DateFrom,
                    DateTo = criteria.DateTo,
                    WeekStartEntry = criteria.WeekStartEntry,
                }).FirstOrDefault());

                if (timesheetOverdueSummary != null)
                {
                    // Get Users Timeoffs
                    var timeOffRanges = await _timeoffService.SearchTimeoffRangesAsync(new TimeoffRangesCriteriaDto
                    {
                        UserId = criteria.UserId,
                    });

                    foreach (var timesheet in timesheetOverdueSummary.UnsubmittedTimesheets)
                    {
                        timesheet.TimeoffHours = timeOffRanges.Data
                        .Where(range => range.ApprovalStatus != ApprovalStatus.Cancelled &&
                                        range.ApprovalStatus != ApprovalStatus.Rejected)
                        .Where(range => range.Timeoffs.Any(timeoff => timeoff.DateEntry >= timesheet.DateFrom &&
                                       timeoff.DateEntry <= timesheet.DateTo &&
                                       timeoff.Type != TimeoffType.TimeOffInLieu))
                        .Sum(ranges => ranges.Timeoffs.Where(timeoff => timeoff.DateEntry >= timesheet.DateFrom &&
                                       timeoff.DateEntry <= timesheet.DateTo &&
                                       timeoff.Type != TimeoffType.TimeOffInLieu).Sum(timeOff => timeOff.DurationInHours));
                    }

                    // Get overdue offset
                    var overdueSetting = await _overdueSettingQuery.GetQuery(new TimesheetOverdueSettingCriteria
                    {
                        UserId = criteria.UserId ?? UserContext.UserId,
                        CompanyId = UserContext.CompanyId,
                    }).FirstOrDefaultAsync();

                    int.TryParse(overdueSetting?.Value ?? "0", out var overdueOffsetValue);

                    var overdueOffset = DateTimeOffset.Now.AddDays(overdueOffsetValue * -1);

                    var dateFrom = timesheetOverdueSummary.TimesheetsDateFrom.OrderBy(dateFrom => dateFrom).FirstOrDefault();
                    var date = NodatimeUtility.ConvertDateTimeToInstant(overdueOffset.DateTime);
                    var weekRange = NodatimeUtility.GetWeeksByDateRange(dateFrom, date);
                    var unregisteredWeek = weekRange.Where(range =>
                        !timesheetOverdueSummary.TimesheetsDateFrom.Any(dateFrom => dateFrom == range.StartDate)
                        );

                    if (unregisteredWeek.Any())
                    {
                        var noTimesheet = unregisteredWeek.Select(week =>
                            new TimesheetOverdueDto
                            {
                                DateFrom = week.StartDate.Value,
                                DateTo = week.EndDate.Value,
                                TimeoffHours = timeOffRanges.Data
                                    .Where(ranges => ranges.Timeoffs.Any(timeoff =>
                                        timeoff.DateEntry >= week.StartDate.Value &&
                                        timeoff.DateEntry <= week.EndDate.Value))
                                    .Sum(ranges => ranges.Timeoffs.Sum(timeoff => timeoff.DurationInHours))
                            })
                            .Where(entity => entity.TotalHours.Equals(0));

                        if (noTimesheet.Any())
                        {
                            timesheetOverdueSummary.UnsubmittedTimesheets.AddRange(noTimesheet);
                        }
                    }

                    var timesheets = timesheetOverdueSummary.UnsubmittedTimesheets
                        .Where(entity => entity.TotalHours.Equals(0))
                        .ToList();

                    return Response<List<TimesheetOverdueDto>>.Success(timesheets, timesheets.Count);
                }

                return Response<List<TimesheetOverdueDto>>.Success(new List<TimesheetOverdueDto>());
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<TimesheetOverdueDto>>.BadRequestError(
                    $"Error while retrieving timesheet overdue.");
            }
        }

        public async Task<Response<TimesheetDto>> GetUserTimesheetByDateAsync(
            string dateString,
            Guid? userId = null)
        {
            try
            {
                var timesheet = await _query.GetQuery(
                    new TimesheetCriteria() 
                    {
                        WeekStartEntry = NodatimeUtility.ConvertStringToInstant(dateString),
                        UserId = userId ?? UserContext.UserId,
                        CanEditOthers = UserContext.IsManager(),
                        ShowAllByTenant = true
                    }).FirstOrDefaultAsync();

                if (timesheet != null && timesheet.TimesheetDailies.IsNullOrEmpty())
                    timesheet.TimesheetDailies = NodatimeUtility.GetDatesInBetween(timesheet.DateFrom, timesheet.DateTo, true)
                        .Select(date => new TimesheetDailyDto()
                        {
                            DateEntry = date,
                            TimesheetEntries = new List<TimesheetEntryDto>()
                        }).ToArray();

                return Response<TimesheetDto>.Success(timesheet);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<TimesheetDto>.BadRequestError(
                    $"Error while retrieving timesheet for date entry {dateString}.");
            }
        }

        public async Task<Response<TimesheetDto>> CloneTimesheetAsync(
            Guid id,
            string dateString)
        {
            try
            {
                var timesheet = await Task.Run(() => _query.GetQuery(
                    new TimesheetCriteria() { Id = id }).FirstOrDefault());
                if (timesheet == null)
                    return Response<TimesheetDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.EntityNotFound, id));

                var weekRange = NodatimeUtility.GetWeekRangeByDate(NodatimeUtility.ConvertStringToInstant(dateString));
                var startDate = NodatimeUtility.ConvertToDateString(weekRange.StartDate.Value);

                // Validate Timesheet if already exist and not drafted.
                // Delete existing timesheet if exist
                var weekTimesheet = await GetUserTimesheetByDateAsync(startDate);
                var payload = new TimesheetSaveDto();
                if (weekTimesheet != null && weekTimesheet.Data != null)
                {
                    if (weekTimesheet.Data.ApprovalStatus == ApprovalStatus.Approved ||
                        weekTimesheet.Data.ApprovalStatus == ApprovalStatus.WaitingForApproval ||
                        weekTimesheet.Data.ApprovalStatus == ApprovalStatus.Rejected ||
                        weekTimesheet.Data.ApprovalStatus == ApprovalStatus.Cancelled)
                    {
                        return Response<TimesheetDto>.BadRequestError(
                            $"Timesheet to be created Start Date:{weekTimesheet.Data.DateFrom.GetDateStringByFormat("{0:MMM dd yyyy}")} to End Date: {weekTimesheet.Data.DateTo.GetDateStringByFormat("{0:MMM dd yyyy}")} is on-going." +
                            $" Kindly check the target timesheet date to created.");
                    }
                    else
                    {
                        var deleteResponse = await DeleteEntityAsync<Timesheet, TimesheetDto>(weekTimesheet.Data.Id);
                        if (deleteResponse.Failed)
                            return Response<TimesheetDto>.UnprocessableEntityError(
                                deleteResponse.Errors.ToArray());
                    }
                }

                // Clone timeshet, daily and entries
                var userDailyIds = new List<Guid>();
                var clonedDailies = new List<TimesheetSaveDailyDto>();
                var dailyDates = NodatimeUtility.GetDatesInBetween(weekRange.StartDate.Value, weekRange.EndDate.Value, true);
                foreach (var dailyDate in dailyDates)
                {
                    var clonedDaily = new TimesheetSaveDailyDto()
                    {
                        DateEntry = dailyDate,
                        TimesheetEntries = new List<TimesheetSaveEntryDto>()
                    };

                    // Copy based from available days
                    var previousDaily = timesheet.TimesheetDailies
                        .LastOrDefault(daily => daily.DateEntry.InUtc().DayOfWeek == dailyDate.InUtc().DayOfWeek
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
                                Comment = entry.Comment,
                                BillingType = entry.BillingType
                            });
                    }
                    clonedDailies.Add(clonedDaily);
                }

                // Re-create timesheet based from target timesheet data
                payload = new TimesheetSaveDto() { TimesheetDailies = clonedDailies };
                var createResponse = await SaveTimesheetAsync(payload);
                return createResponse;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<TimesheetDto>.BadRequestError(
                    $"Error while creating clone timesheet: {id}.");
            }
        }

        public async Task<Response<List<TimesheetStatusDto>>> GetTimesheetStatusMonthAsync(
            TimesheetStatusCriteriaDto criteria)
        {
            try
            {
                if (criteria.ShowAllUsers && !UserContext.HasPermission(PermissionCode.TimesheetViewOtherUsers))
                    return Response<List<TimesheetStatusDto>>.ForbiddenRequestError(
                        Resource.GetString(CoreResource.RequestUnauthorized));

                var summaryCriteria = Mapper.Map<TimesheetStatusMonthCriteria>(criteria);
                var summary = await Task.Run(() => _statusMonthQuery.GetQuery(summaryCriteria).ToList());
                var totalCount = _statusMonthQuery.GetTotalCount();

                return Response<List<TimesheetStatusDto>>.Success(summary, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<TimesheetStatusDto>>.BadRequestError(
                    $"Error while retrieving timesheet summary.");
            }
        }

        public async Task<Response<WeekRangeDateDto>> GetWeekDateCoverage(string date)
        {
            try
            {
                var weekRange = DateOnlyUtility.GetWeekRangeDateOnlyByDate(date);

                return Response<WeekRangeDateDto>.Success(new WeekRangeDateDto
                {
                    StartDate = weekRange.StartDate.Value,
                    EndDate = weekRange.EndDate.Value
                });
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return Response<WeekRangeDateDto>.BadRequestError(
                    $"Error while getting the week coverage.");
            }
        }

        public async Task<Response<List<TimesheetDto>>> GetGenerateReportTimesheetAsync(ReportGenerateTimesheetCriteriaDto criteria)
        {
            try
            {
                var queryFilter = Mapper.Map<ReportGenerateTimesheetQueryFilter>(criteria);
                var timesheet = await _reportGenerateTimesheetQuery.GetQuery(queryFilter).ToListAsync();
                var totalCount = _reportGenerateTimesheetQuery.GetTotalCount();

                return Response<List<TimesheetDto>>.Success(timesheet, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<TimesheetDto>>.BadRequestError(
                    $"Error while retrieving timesheets.");
            }
        }

        private Response<bool> ValidateTimesheetEntities(TimesheetSaveDto payload)
        {
            if (payload.TimesheetDailies.IsNullOrEmpty())
            {
                return Response<bool>.UnprocessableEntityError(
                    $"Timesheet dailies is empty.");
            }

            foreach (var timesheetDaily in payload.TimesheetDailies)
                if (timesheetDaily.TimesheetEntries.IsNullOrEmpty())
                    timesheetDaily.TimesheetEntries = new List<TimesheetSaveEntryDto>();

            // Check Coverage
            var weekRange = DateOnlyUtility.GetWeekRangeByDate(
                payload.TimesheetDailies.FirstOrDefault()
                .DateEntry.ToDateOnly());

            var startDate = payload.TimesheetDailies.Min(t => t.DateEntry).ToDateOnly();
            var endDate = payload.TimesheetDailies.Max(t => t.DateEntry).ToDateOnly();

            if (startDate != weekRange.StartDate && endDate != weekRange.EndDate)
            {
                Logger.LogError("Coverage of start and end date is not correct. {StartDate}-{EndDate}", startDate, endDate);
                return Response<bool>.UnprocessableEntityError(
                    $"Timesheet coverage is incorrect. {startDate}-{endDate}. Please try again.");
            }

            return Response<bool>.Success(true);
        }

        private async Task AssignProjectResource(TimesheetDto timesheet)
        {
            var taskIds = timesheet.TimesheetDailies
                .SelectMany(daily => daily.TimesheetEntries.Select(entry => entry.TaskId))
                .Where(id => id.HasValue)
                .Select(id => id.Value)
                .Distinct();

            if (taskIds.Any())
                await _projectResourceService.AssignUserOnProjectResourceByTaskIdsAsync(timesheet.UserId, taskIds);

            return;
        }
    }
}

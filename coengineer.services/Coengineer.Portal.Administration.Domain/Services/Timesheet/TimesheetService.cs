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
using Coengineer.Portal.Administration.DataLayer;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Administration.Domain
{
    public class TimesheetService : EntityServiceBase<AdministrationDbContext>, ITimesheetService
    {
        private readonly IEventBus _eventBus;
        private readonly ITimeoffService _timeoffService;

        private readonly ITimesheetStatusMonthQuery _statusMonthQuery;

        public TimesheetService(
            AdministrationDbContext context,
            IUserContext userContext,
            IMapper mapper,
            IEventBus eventBus,
            ILogger<TimesheetService> logger,

            ITimeoffService timeoffService,

            ITimesheetStatusMonthQuery statusMonthQuery)
            : base(context, userContext, mapper, logger)
        {
            _eventBus = eventBus;
            _timeoffService = timeoffService;

            _statusMonthQuery = statusMonthQuery;
        }

        public async Task<Response<List<TimesheetDto>>> GetTimesheetsAsync(
            Request<TimesheetsCriteria> request)
        {
            var queryRequest = new GetTimesheetsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();

            if (queryResult.Failed)
            {
                return Response<List<TimesheetDto>>.DatabaseRequestError(queryResult.ErrorMessage);
            }

            var mappedEntities = await UpdateTimesheetTimeoffInfoAsync<TimesheetDto>(
                queryResult.Data,
                request.Criteria.TimeoffIds);

            return Response<List<TimesheetDto>>.Success(mappedEntities.ToList(), queryResult.TotalCount);
        }

        public async Task<Response<TimesheetDto>> GetTimesheetAsync(Guid id)
        {
            var criteria = new TimesheetsCriteria() { Id = id, IncludeEntry = true, SortEntries = true };
            var request = new Request<TimesheetsCriteria>(criteria);
            var query = new GetTimesheetsQuery(DbContext, request);
            var result = await query.ExecuteQueryAsync();
            if (result.Failed)
            {
                return Response<TimesheetDto>.DatabaseRequestError(result.ErrorMessage);
            }

            var mappedEntity = Mapper.Map<TimesheetDto>(result.Data.FirstOrDefault());
            return Response<TimesheetDto>.Success(mappedEntity);
        }

        public async Task<Response<TimesheetDto>> SaveTimesheetAsync(TimesheetSaveDto payload)
        {
            var validationErrors = ValidateProperties(payload);
            if (!validationErrors.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.UnprocessableEntityError)
                };
                return Response<TimesheetDto>.BadRequestError(error);
            }

            // TODO: Improve this, put all the functionalities in Command Level in DataLayer
            // to scope the saving of timesheet
            var responseId = Guid.Empty;
            var timesheet = new DataLayer.Timesheet();

            if (payload.Id.HasValue && !Equals(payload.Id, Guid.Empty))
            {
                var criteria = new TimesheetsCriteria() { Id = payload.Id.Value, IncludeEntry = true };
                var request = new Request<TimesheetsCriteria>(criteria);
                var query = new GetTimesheetsQuery(DbContext, request);
                var result = await query.ExecuteQueryAsync();
                if (result.Failed)
                    return null;

                timesheet = result.Data.FirstOrDefault();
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
                    return Response<TimesheetDto>.DatabaseRequestError(updateResult.ErrorMessage);
                }
                responseId = updateResult.Data.FirstOrDefault().Id;
            }
            else
            {
                var createRequest = new CreateEntitiesCommand<DataLayer.Timesheet>(
                    DbContext, timesheet);
                var createResult = await createRequest.ExecuteAsync();
                if (createResult.Failed)
                {
                    return Response<TimesheetDto>.DatabaseRequestError(createResult.ErrorMessage);
                }
                responseId = createResult.Data.FirstOrDefault().Id;
            }

            if (!entryForDeletion.IsNullOrEmpty())
            {
                var command = new DeleteEntitiesCommand<TimesheetEntry>(DbContext, entryForDeletion.ToArray());
                var deleteResponse = await command.ExecuteAsync();
                if (deleteResponse.Failed)
                {
                    return Response<TimesheetDto>.DatabaseRequestError(deleteResponse.ErrorMessage);
                }
            }

            if (!dailyForDeletion.IsNullOrEmpty())
            {
                var command = new DeleteEntitiesCommand<TimesheetDaily>(DbContext, dailyForDeletion.ToArray());
                var deleteResponse = await command.ExecuteAsync();
                if (deleteResponse.Failed)
                {
                    return Response<TimesheetDto>.DatabaseRequestError(deleteResponse.ErrorMessage);
                }
            }
            var entityResponse = await GetTimesheetAsync(responseId);

            // Dispatch the creation of approval history
            var eventPayload = new ExecuteApprovalActionEvent()
            {
                ExecutorUserId = UserContext.UserId,
                Requests = new List<ApprovalActionRequestDto>()
                {
                    ApprovalActionRequestDto.CreateDraftRequest(
                        entityResponse.Data.UserId,
                        entityResponse.Data.Id,
                        EntityType.Timesheet)
                }
            };
            _eventBus.Publish(eventPayload);

            // Attach the job to action response
            entityResponse.Data.ApprovalStatus = ApprovalStatus.Drafted;
            return entityResponse;
        }
        public async Task<Response<List<TimesheetDto>>> GetOverdueTimesheetAsync(
            Request<TimesheetOverduesCriteria> request)
        {
            var query = new GetOverdueTimesheetsQuery(DbContext, request);
            var queryResult = await query.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                return Response<List<TimesheetDto>>.DatabaseRequestError(queryResult.ErrorMessage);
            }

            // Get Unregistered Timesheet week
            var timesheetList = queryResult.Data.ToList();
            if (!timesheetList.IsNullOrEmpty())
            {
                var data = timesheetList.OrderBy(range => range.DateFrom).Take(1);
                var dateToday = NodatimeUtility.ConvertDateTimeToInstant(
                    DateTimeOffset.UtcNow.AddDays(request.Criteria.OverdueOffset * -1).DateTime);
                var weekRange = NodatimeUtility.GetWeeksByDateRange(data.FirstOrDefault().DateFrom, dateToday);
                var unregisteredWeek = weekRange.Where(range =>
                    !timesheetList.Exists(timesheet => timesheet.DateFrom == range.StartDate)
                    );

                timesheetList.AddRange(
                    unregisteredWeek.Select(week =>
                    {
                        return new DataLayer.Timesheet() {
                            UserId = request.Criteria.UserId.Value,
                            DateFrom = week.StartDate.Value,
                            DateTo = week.EndDate.Value };
                    }).ToList()
                );

                queryResult.Data = timesheetList.AsEnumerable();
            }

            var mappedEntities = await UpdateTimesheetTimeoffInfoAsync<TimesheetDto>(
                queryResult.Data,
                request.Criteria.TimeoffIds);

            return Response<List<TimesheetDto>>.Success(mappedEntities.ToList(), queryResult.TotalCount);
        }

        public async Task<Response<List<TimesheetReportResponseDto>>> GetTimesheetReportsAsync(
            Request<TimesheetsCriteria> criteria)
        {
            var queryRequest = new GetTimesheetReportsQuery(DbContext, criteria);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                return Response<List<TimesheetReportResponseDto>>.DatabaseRequestError(queryResult.ErrorMessage);
            }

            var timesheets = await UpdateTimesheetTimeoffInfoAsync<TimesheetDto>(
                queryResult.Data,
                criteria.Criteria.TimeoffIds);

            var timesheetReports = new List<TimesheetReportResponseDto>();
            foreach (var timesheet in timesheets)
            {
                foreach (var daily in timesheet.TimesheetDailies)
                {
                    var timeoffs = timesheet.Timeoffs?.Where(timeoff => timeoff.DateEntry == daily.DateEntry);
                    if (daily.TimesheetEntries.IsNullOrEmpty() && !timeoffs.IsNullOrEmpty())
                        daily.TimesheetEntries = new List<TimesheetEntryDto>() { new TimesheetEntryDto() };

                    foreach (var entry in daily.TimesheetEntries)
                    {
                        var timesheetReport = Mapper.Map<TimesheetReportResponseDto>(timesheet);
                        Mapper.Map(entry, timesheetReport);
                        timesheetReport.DateEntry = daily.DateEntry;
                        timesheetReport.BillableHours = entry.BillingType == BillingType.Billable ? entry.Hours : 0;
                        timesheetReport.NonBillableHours = entry.BillingType == BillingType.NonBillable ? entry.Hours : 0;
                        timesheetReport.TimeoffHours = timeoffs?.Sum(timeoff => timeoff.DurationInHours) ?? 0;
                        timesheetReport.TotalHours = timesheetReport.BillableHours
                            + timesheetReport.NonBillableHours + timesheetReport.TimeoffHours;

                        if (timesheetReport.TimeoffHours > 0 && string.IsNullOrWhiteSpace(timesheetReport.Comment))
                        {
                            var timeoffComments = "Time Off";
                            if (!timeoffs.IsNullOrEmpty())
                            {
                                var timeoffInfo = string.Join("; ", 
                                    timeoffs?.Select(timeoff => $"{timeoff.Type.ToFormattedString()}: {timeoff.Comment}"));
                                timeoffComments = timeoffInfo;
                            }
                            timesheetReport.Comment = timeoffComments;
                            timesheetReport.TimeIn = null;
                            timesheetReport.TimeOut = null;
                        }
                        timesheetReports.Add(timesheetReport);
                    }
                }
            }

            return Response<List<TimesheetReportResponseDto>>.Success(timesheetReports, timesheetReports.Count);
        }

        public async Task<Response<TimesheetDto>> GetUserTimesheetByDateAsync(
            string dateString,
            Guid? userId = null)
        {
            var request = new Request<TimesheetsCriteria>(new TimesheetsCriteria()
            {
                WeekStartEntry = NodatimeUtility.ConvertStringToInstant(dateString),
                UserId = userId ?? UserContext.UserId,
                IncludeEntry = true,
                SortEntries = true
            });
            var query = new GetTimesheetsQuery(DbContext, request);
            var result = await query.ExecuteQueryAsync();
            if (result.Failed)
            {
                return Response<TimesheetDto>.DatabaseRequestError(result.ErrorMessage);
            }

            var mappedEntity = Mapper.Map<TimesheetDto>(result.Data.FirstOrDefault());
            return Response<TimesheetDto>.Success(mappedEntity);
        }

        public async Task<Response<TimesheetDto>> CloneTimesheetAsync(
            Guid id,
            string dateString)
        {
            var criteria = new TimesheetsCriteria() { Id = id, IncludeEntry = true };
            var request = new Request<TimesheetsCriteria>(criteria);

            // Get target timesheet
            var query = new GetTimesheetsQuery(DbContext, request);
            var getResponse = await query.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                return Response<TimesheetDto>.DatabaseRequestError(getResponse.ErrorMessage);
            }
            if (getResponse.Data.IsNullOrEmpty())
            {
                return Response<TimesheetDto>.UnprocessableEntityError(Resource.GetString(CoreResource.EntityNotFound, id));
            }

            // Get the date range based from the provided date
            var targetTimesheet = getResponse.Data.FirstOrDefault();
            var weekRange = NodatimeUtility.GetWeekRangeByDate(NodatimeUtility.ConvertStringToInstant(dateString));
            var startDate = NodatimeUtility.ConvertToDateString(weekRange.StartDate.Value);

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
                var previousDaily = targetTimesheet.TimesheetDailies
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

            // Delete existing timesheet if exist
            var weekTimesheet = await GetUserTimesheetByDateAsync(startDate);
            var payload = new TimesheetSaveDto();
            if (weekTimesheet.Data != null)
            {
                var deleteResponse = await DeleteEntityAsync<DataLayer.Timesheet, TimesheetDto>(weekTimesheet.Data.Id);
                if (deleteResponse.Failed)
                    return deleteResponse;
            }

            // Re-create timesheet based from target timesheet data
            payload = new TimesheetSaveDto() { TimesheetDailies = clonedDailies };
            var createResponse = await SaveTimesheetAsync(payload);
            return createResponse;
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

        private async Task<IEnumerable<TEntity>> UpdateTimesheetTimeoffInfoAsync<TEntity>(
            IEnumerable<DataLayer.Timesheet> timesheets,
            IEnumerable<Guid> timeoffIds)
                where TEntity : TimesheetDto, new()
        {
            var entityList = new List<TEntity>();
            if (timesheets.IsNullOrEmpty())
                return entityList;

            var minMaxDates = NodatimeUtility.GetMinMaxFromEntities(timesheets.ToList(),
                nameof(TimesheetDto.DateFrom),
                nameof(TimesheetDto.DateTo));

            var timeoffCriteria = new TimeoffRangesCriteria()
            {
                StartDate = minMaxDates.StartDate,
                EndDate = minMaxDates.EndDate,
                UserIds = timesheets.Select(timesheet => timesheet.UserId)
            };
            var timeoffRequest = new Request<TimeoffRangesCriteria>(timeoffCriteria);
            var timeoffs = await _timeoffService.SearchTimeoffRangesAsync(timeoffRequest);
            foreach (var timesheet in timesheets)
            {
                var timesheetEntity = Mapper.Map<TEntity>(timesheet);
                var timeoffData = timeoffs.Data
                    .Where(timeoff => timeoff.UserId == timesheet.UserId
                        && (timeoff.StartDate >= timesheet.DateFrom && timeoff.EndDate <= timesheet.DateTo)
                        && (!timeoffIds.IsNullOrEmpty() && timeoffIds.Contains(timeoff.Id)));
                var timesheetOffs = timeoffData.SelectMany(range => range.Timeoffs);
                timesheetEntity.TimeoffHours = timesheetOffs.Sum(timeoff => timeoff.DurationInHours);

                if (!timesheetOffs.IsNullOrEmpty())
                {
                    timesheetEntity.Timeoffs = timesheetEntity.Timeoffs ?? new List<TimeoffDto>();
                    timesheetEntity.Timeoffs.AddRange(timesheetOffs);
                }

                entityList.Add(timesheetEntity);
            }

            return entityList;
        }
    }
}

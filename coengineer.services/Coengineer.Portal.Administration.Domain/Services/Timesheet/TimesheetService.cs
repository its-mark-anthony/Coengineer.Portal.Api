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

namespace Coengineer.Portal.Administration.Domain
{
    public class TimesheetService : EntityServiceBase<AdministrationDbContext>, ITimesheetService
    {
        private readonly ITimeoffService _timeoffService;
        private readonly IApprovalService _approvalService;

        private readonly ITimesheetListQuery _listQuery;
        private readonly ITimesheetEntrySaveCommand _saveCommand;
        private readonly ITimesheetStatusMonthQuery _statusMonthQuery;

        public TimesheetService(
            AdministrationDbContext context,
            IUserContext userContext,
            IMapper mapper,
            ILogger<TimesheetService> logger,

            IApprovalService approvalService,
            ITimeoffService timeoffService,

            ITimesheetListQuery listQuery,
            ITimesheetEntrySaveCommand saveCommand,
            ITimesheetStatusMonthQuery statusMonthQuery)
            : base(context, userContext, mapper, logger)
        {
            _timeoffService = timeoffService;
            _approvalService = approvalService;

            _listQuery = listQuery;
            _saveCommand = saveCommand;
            _statusMonthQuery = statusMonthQuery;
        }

        public async Task<Response<List<TimesheetDto>>> GetTimesheetsAsync(
            TimesheetsCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<TimesheetListCriteria>(criteria);
                var timesheet = await Task.Run(() => _listQuery.GetQuery(listCriteria).ToList());
                var totalCount = _listQuery.GetTotalCount();

                return Response<List<TimesheetDto>>.Success(timesheet, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<TimesheetDto>>.BadRequestError(
                    $"Error while retrieving timesheets.");
            }
        }

        public async Task<Response<TimesheetDto>> GetTimesheetAsync(Guid id)
        {
            try
            {
                var timesheet = await Task.Run(() => _listQuery.GetQuery(
                    new TimesheetListCriteria() { Id = id }).FirstOrDefault());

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
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                ValidateTimesheetEntities(payload);

                var commandModel = Mapper.Map<TimesheetSaveCommandModel>(payload);
                await _saveCommand.ExecuteAsync(commandModel);
                var entityResult = _saveCommand.GetResult();

                // Dispatch the creation of approval history
                await _approvalService.DispatchApprovalActionAsync(
                    ApprovalActionRequestDto.CreateDraftRequest(
                        UserContext.UserId,
                        entityResult.Id,
                        EntityType.Timesheet));

                var timesheet = await Task.Run(() => _listQuery.GetQuery(
                    new TimesheetListCriteria() { Id = entityResult.Id })
                .FirstOrDefault());

                return Response<TimesheetDto>.Success(timesheet);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<TimesheetDto>.BadRequestError(
                    $"Error while saving timesheet.");
            }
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

        public async Task<Response<TimesheetDto>> GetUserTimesheetByDateAsync(
            string dateString,
            Guid? userId = null)
        {
            try
            {
                var timesheet = await Task.Run(() => _listQuery.GetQuery(
                    new TimesheetListCriteria() 
                    {
                        WeekStartEntry = NodatimeUtility.ConvertStringToInstant(dateString),
                        UserId = userId ?? UserContext.UserId,
                    }).FirstOrDefault());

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
                var timesheet = await Task.Run(() => _listQuery.GetQuery(
                    new TimesheetListCriteria() { Id = id }).FirstOrDefault());
                if (timesheet != null)
                    return Response<TimesheetDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.EntityNotFound, id));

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

                // Delete existing timesheet if exist
                var weekTimesheet = await GetUserTimesheetByDateAsync(startDate);
                var payload = new TimesheetSaveDto();
                if (weekTimesheet.Data != null)
                {
                    var deleteResponse = await DeleteEntityAsync<Timesheet, TimesheetDto>(weekTimesheet.Data.Id);
                    if (deleteResponse.Failed)
                        return Response<TimesheetDto>.UnprocessableEntityError(
                            deleteResponse.Errors.ToArray());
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

        private static void ValidateTimesheetEntities(TimesheetSaveDto payload)
        {
            if (payload.TimesheetDailies.IsNullOrEmpty()) { return; }

            foreach (var timesheetDaily in payload.TimesheetDailies)
            {
                if (timesheetDaily.TimesheetEntries.IsNullOrEmpty())
                    timesheetDaily.TimesheetEntries = new List<TimesheetSaveEntryDto>();

                foreach (var timesheetEntry in timesheetDaily.TimesheetEntries)
                    if (timesheetEntry.TimeIn == timesheetEntry.TimeOut)
                        throw new Exception(Resource.GetString(TimesheetResource.TimesheetEntryZeroDuration));
            }
        }
    }
}

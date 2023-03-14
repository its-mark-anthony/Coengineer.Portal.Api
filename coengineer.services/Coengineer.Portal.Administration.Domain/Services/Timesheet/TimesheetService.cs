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
        private readonly IApprovalService _approvalService;
        private readonly IProjectResourceService _projectResourceService;

        private readonly ITimesheetListQuery _listQuery;
        private readonly ITimesheetOverdueQuery _overdueQuery;
        private readonly ITimesheetEntrySaveCommand _saveCommand;
        private readonly ITimesheetStatusMonthQuery _statusMonthQuery;

        public TimesheetService(
            AdministrationDbContext context,
            IUserContext userContext,
            IMapper mapper,
            ILogger<TimesheetService> logger,

            IApprovalService approvalService,
            IProjectResourceService projectResourceService,

            ITimesheetListQuery listQuery,
            ITimesheetOverdueQuery overdueQuery,
            ITimesheetEntrySaveCommand saveCommand,
            ITimesheetStatusMonthQuery statusMonthQuery)
            : base(context, userContext, mapper, logger)
        {
            _approvalService = approvalService;
            _projectResourceService = projectResourceService;

            _listQuery = listQuery;
            _overdueQuery = overdueQuery;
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
                    new TimesheetListCriteria()
                    { 
                        Id = id,
                        CanEditOthers = UserContext.IsManager()
                    }).FirstOrDefault());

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

        public async Task<Response<List<TimesheetDto>>> GetOverdueTimesheetAsync(
            TimesheetOverduesCriteriaDto criteria)
        {
            try
            {
                var listing = Mapper.Map<TimesheetOverduesCriteria>(criteria);
                var timesheet = await Task.Run(() => _overdueQuery.GetQuery(listing).ToList());
                return Response<List<TimesheetDto>>.Success(timesheet, timesheet.Count);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<TimesheetDto>>.BadRequestError(
                    $"Error while retrieving timesheet overdue.");
            }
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
                        CanEditOthers = UserContext.IsManager()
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

        private static void ValidateTimesheetEntities(TimesheetSaveDto payload)
        {
            if (payload.TimesheetDailies.IsNullOrEmpty()) { return; }

            foreach (var timesheetDaily in payload.TimesheetDailies)
                if (timesheetDaily.TimesheetEntries.IsNullOrEmpty())
                    timesheetDaily.TimesheetEntries = new List<TimesheetSaveEntryDto>();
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

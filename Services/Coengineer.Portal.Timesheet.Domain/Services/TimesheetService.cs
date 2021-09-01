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

        public async Task<Response<TimesheetDetailsDto>> GetTimesheetAsync(Guid id)
        {
            var request = new Request<TimesheetsCriteria>() { Criteria = new TimesheetsCriteria() { Id = id } };
            request.Criteria.IncludeSortChildren(true, true);

            var query = new GetTimesheetsQuery(DbContext, request);
            var result = await query.ExecuteQueryAsync();
            if (result.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = result.ErrorMessage
                };
                return Response<TimesheetDetailsDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<TimesheetDetailsDto>(result.Data.FirstOrDefault());
            return Response<TimesheetDetailsDto>.Success(mappedEntity);
        }

        public async Task<Response<List<TimesheetDto>>> GetTimesheetsAsync(
            Request<TimesheetsCriteria> request)
        {
            request.Criteria.IncludeSortChildren(true, false);

            var queryRequest = new GetTimesheetsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();

            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<List<TimesheetDto>>.BadRequestError(error);
            }

            //var mappedEntities = Mapper.Map<List<TimesheetDto>>(queryResult.Data);
            var mappedEntities = await UpdateTimesheetTimeoffInfoAsync<TimesheetDto>(
                queryResult.Data,
                request.Criteria.TimeoffIds);

            return Response<List<TimesheetDto>>.Success(mappedEntities.ToList(), queryResult.TotalCount);
        }

        public async Task<Response<TimesheetDetailsDto>> SaveTimesheetAsync(TimesheetSaveDto payload)
        {
            var validationErrors = ValidateProperties(payload);
            if (!validationErrors.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.UnprocessableEntityError)
                };
                return Response<TimesheetDetailsDto>.BadRequestError(error);
            }

            // TODO: Improve this, put all the functionalities in Command Level in DataLayer
            // to scope the saving of timesheet
            var responseId = Guid.Empty;
            var timesheet = new DataLayer.Timesheet();

            if (payload.Id.HasValue && !Equals(payload.Id, Guid.Empty))
            {
                var request = new Request<TimesheetsCriteria>()
                {
                    Criteria = new TimesheetsCriteria() { Id = payload.Id.Value }
                };
                request.Criteria.IncludeSortChildren(true, false);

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
                    var error = new Error()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = updateResult.ErrorMessage
                    };
                    return Response<TimesheetDetailsDto>.BadRequestError(error);
                }
                responseId = updateResult.Data.FirstOrDefault().Id;
            }
            else
            {
                var createRequest = new CreateEntitiesCommand<DataLayer.Timesheet>(DbContext, timesheet);
                var createResult = await createRequest.ExecuteAsync();
                if (createResult.Failed)
                {
                    var error = new Error()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = createResult.ErrorMessage
                    };
                    return Response<TimesheetDetailsDto>.BadRequestError(error);
                }
                responseId = createResult.Data.FirstOrDefault().Id;
            }

            if (!entryForDeletion.IsNullOrEmpty())
            {
                var command = new DeleteEntitiesCommand<TimesheetEntry>(DbContext, entryForDeletion.ToArray());
                var deleteResponse = await command.ExecuteAsync();
                if (deleteResponse.Failed)
                {
                    var error = new Error()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = deleteResponse.ErrorMessage
                    };
                    return Response<TimesheetDetailsDto>.BadRequestError(error);
                }
            }

            if (!dailyForDeletion.IsNullOrEmpty())
            {
                var command = new DeleteEntitiesCommand<TimesheetDaily>(DbContext, dailyForDeletion.ToArray());
                var deleteResponse = await command.ExecuteAsync();
                if (deleteResponse.Failed)
                {
                    var error = new Error()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = deleteResponse.ErrorMessage
                    };
                    return Response<TimesheetDetailsDto>.BadRequestError(error);
                }
            }
            var entityResponse = await GetTimesheetAsync(responseId);

            // Dispatch the creation of approval history
            var eventPayload = new ExecuteApprovalActionEvent()
            {
                ExecutorUserId = UserContext.GetInstance().UserId,
                Requests = new List<ApprovalActionRequestDto>()
                {
                    ApprovalActionRequestDto.CreateDraftRequest(
                        entityResponse.Data.UserId,
                        entityResponse.Data.Id,
                        ModuleCode.Timesheet)
                },
                JobDataSummary = new JobSummaryDto()
                {
                    JobId = Guid.NewGuid(),
                    JobType = JobType.Approval,
                    ReferenceObject = payload.ReferenceObject
                }
            };
            _eventBus.Publish(eventPayload);

            // Attach the job to action response
            entityResponse.Data.JobSummary = eventPayload.JobDataSummary;
            entityResponse.Data.Status = ApprovalStatus.Drafted;
            return entityResponse;
        }

        public async Task<Response<List<TimesheetDto>>> SearchTimesheetOverdueAsync(
            Request<TimesheetOverduesCriteria> request)
        {
            var query = new GetOverdueTimesheetsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<List<TimesheetDto>>.BadRequestError(error);
            }

            var overdueTimesheets = await UpdateTimesheetTimeoffInfoAsync<TimesheetDto>(
                response.Data,
                request.Criteria.TimeoffIds);

            return Response<List<TimesheetDto>>.Success(overdueTimesheets.ToList(), response.TotalCount);
        }

        public async Task<Response<List<TimesheetReportResponseDto>>> GetTimesheetReportsAsync(
            Request<TimesheetsCriteria> criteria)
        {
            criteria.Criteria.IncludeSortChildren(true, true);

            var queryRequest = new GetTimesheetReportsQuery(DbContext, criteria);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<List<TimesheetReportResponseDto>>.BadRequestError(error);
            }

            var timesheets = await UpdateTimesheetTimeoffInfoAsync<TimesheetDetailsDto>(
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

        public async Task<Response<TimesheetDetailsDto>> GetUserTimesheetByDateAsync(
            string dateString,
            Guid? userId = null)
        {
            var request = new Request<TimesheetsCriteria>(new TimesheetsCriteria()
            {
                WeekStartEntry = NodatimeUtility.ConvertStringToInstant(dateString),
                UserId = userId ?? UserContext.GetInstance().UserId
            });
            request.Criteria.IncludeSortChildren(true, true);

            var query = new GetTimesheetsQuery(DbContext, request);
            var result = await query.ExecuteQueryAsync();
            if (result.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = result.ErrorMessage
                };
                return Response<TimesheetDetailsDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<TimesheetDetailsDto>(result.Data.FirstOrDefault());
            return Response<TimesheetDetailsDto>.Success(mappedEntity);
        }

        public async Task<Response<TimesheetDetailsDto>> CloneTimesheetAsync(
            Guid id,
            string dateString)
        {
            var request = new Request<TimesheetsCriteria>(new TimesheetsCriteria() { Id = id });
            request.Criteria.IncludeSortChildren(true, true);

            // Get target timesheet
            var query = new GetTimesheetsQuery(DbContext, request);
            var getResponse = await query.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                };
                return Response<TimesheetDetailsDto>.BadRequestError(error);
            }
            if (getResponse.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.EntityNotFound, id)
                };
                return Response<TimesheetDetailsDto>.UnprocessableEntityError(error);
            }

            // Get the date range based from the provided date
            var targetTimesheet = getResponse.Data.FirstOrDefault();
            var weekRange = NodatimeUtility.GetWeekRangeByDate(NodatimeUtility.ConvertStringToInstant(dateString));
            var startDate = NodatimeUtility.ConvertToDateString(weekRange.MinDate.Value);

            // Clone timeshet, daily and entries
            var userDailyIds = new List<Guid>();
            var clonedDailies = new List<TimesheetSaveDailyDto>();
            var dailyDates = NodatimeUtility.GetDatesInBetween(weekRange.MinDate.Value, weekRange.MaxDate.Value, true);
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
                var deleteResponse = await DeleteEntityAsync<DataLayer.Timesheet, TimesheetDetailsDto>(weekTimesheet.Data.Id);
                if (deleteResponse.Failed)
                    return deleteResponse;
            }

            // Re-create timesheet based from target timesheet data
            payload = new TimesheetSaveDto() { TimesheetDailies = clonedDailies };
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

        private async Task<IEnumerable<TEntity>> UpdateTimesheetTimeoffInfoAsync<TEntity>(
            IEnumerable<DataLayer.Timesheet> timesheets,
            IEnumerable<Guid> timeoffIds)
                where TEntity : TimesheetDto, new()
        {
            var entityList = new List<TEntity>();
            if (timesheets.IsNullOrEmpty())
                return entityList;

            var minMaxDates = NodatimeUtility.GetMinMaxFromEntities(timesheets.ToList(),
                nameof(TimesheetDetailsDto.DateFrom),
                nameof(TimesheetDetailsDto.DateTo));

            var timeoffCriteria = new TimeoffRangesCriteria()
            {
                StartDate = minMaxDates.MinDate,
                EndDate = minMaxDates.MaxDate,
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
                        && timeoffIds.Contains(timeoff.Id));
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

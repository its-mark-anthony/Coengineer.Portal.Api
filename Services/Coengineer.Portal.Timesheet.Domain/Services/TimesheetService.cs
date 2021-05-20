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
            request.Criteria.SortTimesheet = true;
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

            var mappedEntities = Mapper.Map<List<TimesheetDto>>(queryResult.Data);
            return Response<List<TimesheetDto>>.Success(mappedEntities, queryResult.TotalCount);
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
            var approvalHistory = new ApprovalHistoryCreateDto()
            {
                ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleCode = ModuleCode.Timesheet,
                EntityStatus = ApprovalStatus.Drafted,
                ActionStatus = ApprovalAction.Draft,
                EntityId = entityResponse.Data.Id,
                UserId = entityResponse.Data.UserId
            };

            var approvalJobProcess = JobFactoryManager<ApprovalHistoryCreateDto>
                .InitializeFactories(_eventBus)
                .GetJobFactory(JobType.SaveTimesheet);
            var job = approvalJobProcess.GetJobInfo();

            _eventBus.Publish(new CreateApprovalHistoryEvent()
            {
                ApprovalHistoryCreates = new[] { approvalHistory },
                JobId = job.Id.Value,
                JobType = JobType.SaveTimesheet,
                JobReferenceObject = payload.ReferenceObject
            });

            entityResponse.Data.JobSummary = new JobSummaryDto() { Id = job.Id.Value, Type = job.Type };
            return entityResponse;
        }

        public async Task<Response<TimesheetDetailsDto>> SubmitTimesheetAsync(
            Guid id,
            TimesheetStatusDetailsUpdateDto submitPayload)
        {
            var approvalHistory = new ApprovalHistoryCreateDto()
            {
                ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleCode = ModuleCode.Timesheet,
                EntityStatus = ApprovalStatus.WaitingForApproval,
                ActionStatus = ApprovalAction.Submit,
                EntityId = id,
                UserId = submitPayload.UserId,
                Comment = submitPayload.StatusUpdate.Comment
            };

            var approvalJobProcess = JobFactoryManager<ApprovalHistoryCreateDto>
                .InitializeFactories(_eventBus)
                .GetJobFactory(JobType.SubmitTimesheet);
            var job = approvalJobProcess.GetJobInfo();

            _eventBus.Publish(new CreateApprovalHistoryEvent()
            {
                ApprovalHistoryCreates = new[] { approvalHistory },
                JobId = job.Id.Value,
                JobType = JobType.SubmitTimesheet,
                JobReferenceObject = submitPayload.StatusUpdate.ReferenceObject
            });

            var entityResponse = await GetTimesheetAsync(id);
            entityResponse.Data.JobSummary = new JobSummaryDto() { Id = job.Id.Value, Type = job.Type };

            return entityResponse;
        }

        public async Task<Response<TimesheetDetailsDto>> ReopenTimesheetAsync(
            Guid id,
            TimesheetStatusDetailsUpdateDto reopenPayload)
        {
            var approvalHistory = new ApprovalHistoryCreateDto()
            {
                ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleCode = ModuleCode.Timesheet,
                EntityStatus = ApprovalStatus.Reopened,
                ActionStatus = ApprovalAction.Reopen,
                EntityId = id,
                UserId = reopenPayload.UserId,
                Comment = reopenPayload.StatusUpdate.Comment
            };

            var approvalJobProcess = JobFactoryManager<ApprovalHistoryCreateDto>
                .InitializeFactories(_eventBus)
                .GetJobFactory(JobType.ReOpenTimesheet);
            var job = approvalJobProcess.GetJobInfo();

            _eventBus.Publish(new CreateApprovalHistoryEvent()
            {
                ApprovalHistoryCreates = new[] { approvalHistory },
                JobId = job.Id.Value,
                JobType = JobType.ReOpenTimesheet,
                JobReferenceObject = reopenPayload.StatusUpdate.ReferenceObject
            });

            var entityResponse = await GetTimesheetAsync(id);
            entityResponse.Data.JobSummary = new JobSummaryDto() { Id = job.Id.Value, Type = job.Type };

            return entityResponse;
        }

        public async Task<Response<TimesheetDetailsDto>> ApproveTimesheetAsync(
            Guid id,
            TimesheetStatusDetailsUpdateDto approvePayload)
        {
            var approvalHistory = new ApprovalHistoryCreateDto()
            {
                ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleCode = ModuleCode.Timesheet,
                EntityStatus = approvePayload.ApprovalStatus,
                ActionStatus = ApprovalAction.Approve,
                EntityId = id,
                ApproverId = approvePayload.ApproverId,
                Comment = approvePayload.StatusUpdate.Comment,
                UserId = approvePayload.UserId
            };

            var approvalJobProcess = JobFactoryManager<ApprovalHistoryCreateDto>
                .InitializeFactories(_eventBus)
                .GetJobFactory(JobType.ApproveTimesheet);
            var job = approvalJobProcess.GetJobInfo();

            _eventBus.Publish(new CreateApprovalHistoryEvent()
            {
                ApprovalHistoryCreates = new[] { approvalHistory },
                JobId = job.Id.Value,
                JobType = JobType.ApproveTimesheet,
                JobReferenceObject = approvePayload.StatusUpdate.ReferenceObject
            });

            var entityResponse = await GetTimesheetAsync(id);
            entityResponse.Data.JobSummary = new JobSummaryDto() { Id = job.Id.Value, Type = job.Type };

            return entityResponse;
        }

        public async Task<Response<List<TimesheetDetailsDto>>> ApproveBulkTimesheetAsync(
            TimesheetBulkApproveDto bulkApproveDetails)
        {
            var histories = new List<ApprovalHistoryCreateDto>();
            foreach (var approveDetail in bulkApproveDetails.TimesheetApproves)
            {
                histories.Add(new ApprovalHistoryCreateDto()
                {
                    ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                    ModuleCode = ModuleCode.Timesheet,
                    EntityStatus = approveDetail.ApprovalStatus,
                    ActionStatus = ApprovalAction.Approve,
                    EntityId = approveDetail.Id,
                    ApproverId = bulkApproveDetails.ApproverId,
                    Comment = bulkApproveDetails.Comment,
                    UserId = approveDetail.UserId
                });
            }

            var approvalJobProcess = JobFactoryManager<ApprovalHistoryCreateDto>
                .InitializeFactories(_eventBus)
                .GetJobFactory(JobType.ApproveTimesheet);

            var job = approvalJobProcess.GetJobInfo();
            _eventBus.Publish(new CreateApprovalHistoryEvent()
            {
                ApprovalHistoryCreates = histories,
                JobId = job.Id.Value,
                JobType = JobType.ApproveTimesheet,
                JobReferenceObject = bulkApproveDetails.ReferenceObject
            });

            var getQuery = new GetTimesheetsQuery(DbContext, new Request<TimesheetsCriteria>(new TimesheetsCriteria()
            {
                Ids = bulkApproveDetails.TimesheetApproves
                    .Select(timesheet => timesheet.Id).Distinct()
            }));
            var getResponse = await getQuery.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                };
                return Response<List<TimesheetDetailsDto>>.BadRequestError(error);
            }

            var entities = Mapper.Map<List<TimesheetDetailsDto>>(getResponse.Data);
            entities.ForEach(entity => entity.JobSummary = new JobSummaryDto() { Id = job.Id.Value, Type = job.Type });

            return Response<List<TimesheetDetailsDto>>.Success(entities);
        }

        public async Task<Response<TimesheetDetailsDto>> RejectTimesheetAsync(
            Guid id,
            TimesheetStatusDetailsUpdateDto rejectPayload)
        {
            var approvalHistory = new ApprovalHistoryCreateDto()
            {
                ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleCode = ModuleCode.Timesheet,
                EntityStatus = ApprovalStatus.Rejected,
                ActionStatus = ApprovalAction.Reject,
                EntityId = id,
                ApproverId = rejectPayload.ApproverId,
                Comment = rejectPayload.StatusUpdate.Comment,
                UserId = rejectPayload.UserId
            };

            var approvalJobProcess = JobFactoryManager<ApprovalHistoryCreateDto>
                .InitializeFactories(_eventBus)
                .GetJobFactory(JobType.RejectTimesheet);
            var job = approvalJobProcess.GetJobInfo();

            _eventBus.Publish(new CreateApprovalHistoryEvent()
            {
                ApprovalHistoryCreates = new[] { approvalHistory },
                JobId = job.Id.Value,
                JobType = JobType.RejectTimesheet,
                JobReferenceObject = rejectPayload.StatusUpdate.ReferenceObject
            });

            var entityResponse = await GetTimesheetAsync(id);
            entityResponse.Data.JobSummary = new JobSummaryDto() { Id = job.Id.Value, Type = job.Type };

            return entityResponse;
        }

        public async Task<Response<List<TimesheetDetailsDto>>> RejectBulkTimesheetAsync(
            TimesheetBulkRejectDto bulkRejectPayload)
        {
            var histories = new List<ApprovalHistoryCreateDto>();
            foreach (var rejectDetails in bulkRejectPayload.TimesheetRejects)
            {
                histories.Add(new ApprovalHistoryCreateDto()
                {
                    ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                    ModuleCode = ModuleCode.Timesheet,
                    EntityStatus = ApprovalStatus.Rejected,
                    ActionStatus = ApprovalAction.Reject,
                    EntityId = rejectDetails.Id,
                    ApproverId = bulkRejectPayload.ApproverId,
                    Comment = bulkRejectPayload.Comment,
                    UserId = rejectDetails.UserId
                });
            }

            var rejectJobProcess = JobFactoryManager<ApprovalHistoryCreateDto>
                .InitializeFactories(_eventBus)
                .GetJobFactory(JobType.RejectTimesheet);

            var job = rejectJobProcess.GetJobInfo();
            _eventBus.Publish(new CreateApprovalHistoryEvent()
            {
                ApprovalHistoryCreates = histories,
                JobId = job.Id.Value,
                JobType = JobType.RejectTimesheet,
                JobReferenceObject = bulkRejectPayload.ReferenceObject
            });

            var getQuery = new GetTimesheetsQuery(DbContext, new Request<TimesheetsCriteria>(new TimesheetsCriteria()
            {
                Ids = bulkRejectPayload.TimesheetRejects
                    .Select(timesheet => timesheet.Id).Distinct()
            }));
            var getResponse = await getQuery.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                };
                return Response<List<TimesheetDetailsDto>>.BadRequestError(error);
            }

            var entities = Mapper.Map<List<TimesheetDetailsDto>>(getResponse.Data);
            entities.ForEach(entity => entity.JobSummary = new JobSummaryDto() { Id = job.Id.Value, Type = job.Type });

            return Response<List<TimesheetDetailsDto>>.Success(entities);
        }

        public async Task<Response<List<TimesheetApprovalQueueDto>>> SearchApprovalQueueAsync(
            Request<TimesheetsCriteria> request)
        {
            request.Criteria.SortTimesheet = true;
            request.Criteria.IncludeSortChildren(true, true);

            var query = new GetTimesheetsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return Response<List<TimesheetApprovalQueueDto>>.BadRequestError(error);
            }

            var timesheetsQueue = await UpdateTimesheetTimeoffInfoAsync<TimesheetApprovalQueueDto>(
                response.Data,
                request.Criteria.TimeoffIds);
            return Response<List<TimesheetApprovalQueueDto>>.Success(timesheetsQueue.ToList(), response.TotalCount);
        }

        public async Task<Response<List<TimesheetOverdueDto>>> SearchTimesheetOverdueAsync(
            Request<TimesheetsCriteria> request)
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
                return Response<List<TimesheetOverdueDto>>.BadRequestError(error);
            }

            var overdueTimesheets = await UpdateTimesheetTimeoffInfoAsync<TimesheetOverdueDto>(
                response.Data,
                request.Criteria.TimeoffIds);

            return Response<List<TimesheetOverdueDto>>.Success(overdueTimesheets.ToList(), response.TotalCount);
        }

        public async Task<Response<List<TimesheetReportResponseDto>>> GetTimesheetReportsAsync(
            Request<TimesheetsCriteria> criteria)
        {
            criteria.Criteria.SortTimesheet = true;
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

            var timesheets = queryResult.Data;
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

        public async Task<Response<TimesheetDetailsDto>> CloneTimesheetAsync(Guid id)
        {
            var request = new Request<TimesheetsCriteria>(new TimesheetsCriteria() { Id = id });
            request.Criteria.IncludeSortChildren(true, true);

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

            var timesheet = getResponse.Data.FirstOrDefault();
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
                    var error = new Error()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = deleteResponse.ErrorMessage
                    };
                    return Response<TimesheetDetailsDto>.BadRequestError(error);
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

        private async Task<IEnumerable<TEntity>> UpdateTimesheetTimeoffInfoAsync<TEntity>(
            IEnumerable<DataLayer.Timesheet> timesheets,
            IEnumerable<Guid> timeoffIds)
                where TEntity : IApprovable, IApprovalDto, new()
        {
            var entityList = new List<TEntity>();
            if (timesheets.IsNullOrEmpty())
                return entityList;

            var minMaxDates = NodatimeUtility.GetMinMaxFromEntities(timesheets.ToList(),
                nameof(TimesheetDetailsDto.DateFrom),
                nameof(TimesheetDetailsDto.DateTo));

            var timeoffCriteria = new TimeoffsCriteria()
            {
                DateFrom = minMaxDates.MinDate,
                DateTo = minMaxDates.MaxDate,
                UserIds = timesheets.Select(timesheet => timesheet.UserId)
            };
            var timeoffRequest = new Request<TimeoffsCriteria>(timeoffCriteria);
            var timeoffs = await _timeoffService.GetTimeOffsAsync(timeoffRequest);
            foreach (var timesheet in timesheets)
            {
                var timesheetEntity = Mapper.Map<TEntity>(timesheet);
                var timeoffData = timeoffs.Data
                    .Where(timeoff => timeoff.UserId == timesheet.UserId
                        && (timeoff.DateEntry >= timesheet.DateFrom && timeoff.DateEntry <= timesheet.DateTo)
                        && timeoffIds.Contains(timeoff.Id));

                var timesheetOff = timeoffs.Data.Where(timeoff => timeoff.UserId == timesheet.UserId);
                timesheetEntity.TimeoffDuration = timesheetOff.Sum(timeoff => timeoff.DurationInHours);
                entityList.Add(timesheetEntity);
            }

            return entityList;
        }
    }
}

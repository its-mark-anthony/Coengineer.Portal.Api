using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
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
        private readonly ITimesheetDailyService _timesheetDailyService;
        private readonly ITimesheetEntryService _timesheetEntryService;
        private readonly ITimesheetApprovalHistoryService _timesheetApprovalHistoryService;

        public TimesheetService(
            TimesheetDbContext context,
            IMapper mapper,
            ITimesheetDailyService timesheetDailyService,
            ITimesheetEntryService timesheetEntryService,
            ITimesheetApprovalHistoryService timesheetApprovalHistoryService) : base(context, mapper)

        {
            _timesheetDailyService = timesheetDailyService;
            _timesheetEntryService = timesheetEntryService;
            _timesheetApprovalHistoryService = timesheetApprovalHistoryService;
        }

        public override async Task<ServiceEntityResponse<TimesheetDetailsDto>> GetEntityAsync(Guid id)
        {
            var queryRequest = new GetTimesheetQuery(DbContext, id);
            var queryResult = await queryRequest.ExecuteQueryAsync();

            if (queryResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }

            return ResponseEntity(Mapper.Map<TimesheetDetailsDto>(queryResult.Result));
        }

        public override async Task<ServiceCollectionResponse<TimesheetDto>> GetEntitiesAsync(
            DbRequest<TimesheetsCriteria> request)
        {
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
            var offsetDateTime = NodatimeUtility.ConvertDateStringToInstant(dateString);
            var request = new GetTimesheetByDateQuery(offsetDateTime, DbContext);
            var result = await request.ExecuteQueryAsync();
            if (result.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = result.ErrorMessage
                };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }

            return ResponseEntity(Mapper.Map<TimesheetDetailsDto>(result.Result));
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
                var query = new GetTimesheetQuery(DbContext, payload.Id.Value);
                var result = await query.ExecuteQueryAsync();
                if (result.Failed)
                    return null;

                timesheet = result.Result;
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
            var dailyIdsForDeletion = timesheet.TimesheetDailies?
                .Where(daily => !payload.TimesheetDailies.Any(payloadDaily => payloadDaily.Id == daily.Id))
                .Select(daily => daily.Id)
                .ToList();
            var entryIdsForDeletion = timesheet.TimesheetDailies?
                .Select(daily => daily.TimesheetEntries)
                .SelectMany(entry => entry)
                .Where(entry => !payloadEntries.Any(payloadEntry => payloadEntry.Id == entry.Id))
                .Select(entry => entry.Id)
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

            if (dailyIdsForDeletion != null)
            {
                foreach (var dailyId in dailyIdsForDeletion)
                    await _timesheetDailyService.DeleteEntityAsync(dailyId);
            }

            if (entryIdsForDeletion != null)
            {
                foreach (var entryId in entryIdsForDeletion)
                    await _timesheetEntryService.DeleteEntityAsync(entryId);
            }

            return await GetEntityAsync(responseId);
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> SubmitTimesheetAsync(
            Guid id,
            TimesheetStatusUpdateDto submitPayload)
        {
            var queryRequest = new GetTimesheetQuery(DbContext, id);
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

            if (queryResult.Result == null)
            {
                return ResponseUnprocessableEntity<TimesheetDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            if (queryResult.Result.Status != ApprovalStatus.NotSubmitted &&
                queryResult.Result.Status != ApprovalStatus.Reopened)
            {
                return ResponseUnprocessableEntity<TimesheetDetailsDto>(
                    Resource.GetString(TimesheetResource.SubmitUnopenedError, queryResult.Result.Status));
            }

            queryResult.Result.Status = ApprovalStatus.WaitingForApproval;
            queryResult.Result.ApprovalSequenceNumber = 1;
            var updateRequest = new UpdateEntitiesCommand<DataLayer.Timesheet>(DbContext, queryResult.Result);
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
            var queryRequest = new GetTimesheetQuery(DbContext, id);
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

            if (queryResult.Result == null)
            {
                return ResponseUnprocessableEntity<TimesheetDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            if (!new[] { ApprovalStatus.Approved, ApprovalStatus.Rejected, ApprovalStatus.WaitingForApproval }
                .Contains(queryResult.Result.Status))
            {
                return ResponseUnprocessableEntity<TimesheetDetailsDto>(
                    Resource.GetString(TimesheetResource.ReopenApprovedError, queryResult.Result.Status));
            }

            queryResult.Result.Status = ApprovalStatus.Reopened;
            queryResult.Result.ApprovalSequenceNumber = 0;
            var updateRequest = new UpdateEntitiesCommand<DataLayer.Timesheet>(DbContext, queryResult.Result);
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
            var queryRequest = new GetTimesheetForApprovalQuery(DbContext, id);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }

            if (queryResult.Result == null)
            {
                return ResponseUnprocessableEntity<TimesheetDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            if (queryResult.Result.Status != ApprovalStatus.WaitingForApproval)
            {
                return ResponseUnprocessableEntity<TimesheetDetailsDto>(
                    Resource.GetString(TimesheetResource.ApproveError, queryResult.Result.Status));
            }

            queryResult.Result.ApprovalSequenceNumber = approvePayload.ApproverSequenceNumber + 1;
            queryResult.Result.Status = (new[] { ApproverType.Final, ApproverType.Bypass })
                .Contains(approvePayload.ApproverType)
                    ? ApprovalStatus.Approved : ApprovalStatus.WaitingForApproval;

            var updateRequest = new UpdateEntitiesCommand<DataLayer.Timesheet>(DbContext, queryResult.Result);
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
                (approvePayload.ApproverType == ApproverType.Bypass)
                    ? ApprovalStatus.ApprovedBypass : ApprovalStatus.Approved,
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
            var queryRequest = new GetTimesheetForApprovalQuery(DbContext, id);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }

            if (queryResult.Result == null)
            {
                return ResponseUnprocessableEntity<TimesheetDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            if (queryResult.Result.Status != ApprovalStatus.WaitingForApproval)
            {
                return ResponseUnprocessableEntity<TimesheetDetailsDto>(
                    Resource.GetString(TimesheetResource.RejectError, queryResult.Result.Status));
            }

            queryResult.Result.ApprovalSequenceNumber = 0;
            queryResult.Result.Status = ApprovalStatus.Rejected;
            var updateRequest = new UpdateEntitiesCommand<DataLayer.Timesheet>(DbContext, queryResult.Result);
            var updateResult = await updateRequest.ExecuteAsync();
            if (updateResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(TimesheetResource.TimesheetUpdateError)
                };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }

            var response = await CreateApprovalHistory(
                id,
                rejectPayload.ApproverId,
                ApprovalStatus.Rejected,
                rejectPayload.StatusUpdate.Comment);
            if (!response.IsSuccessful)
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
            var query = new GetTimesheetsForApprovalQuery(DbContext, request, payload);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<TimesheetApprovalQueueDto>(error);
            }

            var responseReturn = Mapper.Map<List<TimesheetApprovalQueueDto>>(response.Result);
            return ResponseCollection(responseReturn, response.TotalCount);
        }

        public async Task<ServiceCollectionResponse<TimesheetApprovalQueueDto>> GetApprovalQueueAsync(
            DbRequest<TimesheetsCriteria> request,
            ApprovalPathSummaryListDto payload)
        {
            var query = new GetTimesheetsForPathApprovalQuery(DbContext, request, payload);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<TimesheetApprovalQueueDto>(error);
            }

            var responseReturn = Mapper.Map<List<TimesheetApprovalQueueDto>>(response.Result);
            return ResponseCollection(responseReturn, response.TotalCount);
        }

        public async Task<ServiceEntityResponse<TimesheetStatisticsDto>> GetApprovalStatisticsAsync(
            Guid approverId,
            DbRequest<TimesheetsCriteria> request,
            ApprovalPathSummaryListDto pathSummaryList)
        {
            var query = new GetTimesheetApprovalStatisticsQuery(DbContext, approverId, request, pathSummaryList);
            var result = await query.PerformQueryAsync();

            var myPending = await GetApprovalQueueSummaryAsync(request, pathSummaryList);
            result.Pendings = myPending.TotalCount;

            pathSummaryList.Status = ApprovalStatus.WaitingForApproval;
            var allPending = await GetApprovalQueueAsync(request, pathSummaryList);
            result.PendingOthers = allPending.Data
                .Count(allPendingTimesheet =>
                !myPending.Data.Any(myPendingTimesheet => myPendingTimesheet.Id == allPendingTimesheet.Id));

            return ResponseEntity(result);
        }

        public async Task<ServiceCollectionResponse<TimesheetReportResponseDto>> GetTimesheetReportsAsync(
            DbRequest<TimesheetsCriteria> criteria)
        {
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
                var entries = timesheet.TimesheetDailies
                    .SelectMany(timesheetDaily => timesheetDaily.TimesheetEntries);
                foreach (var entry in entries)
                {
                    var timesheetReport = Mapper.Map<TimesheetReportResponseDto>(timesheet);
                    Mapper.Map(entry, timesheetReport);
                    timesheetReports.Add(timesheetReport);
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
    }
}

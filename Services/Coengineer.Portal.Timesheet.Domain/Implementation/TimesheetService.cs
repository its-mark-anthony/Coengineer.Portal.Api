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
        TimesheetSaveDto>, ITimesheetService
    {
        private readonly TimesheetDbContext _context;
        private readonly IMapper _mapper;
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
            _context = context;
            _mapper = mapper;
            _timesheetDailyService = timesheetDailyService;
            _timesheetEntryService = timesheetEntryService;
            _timesheetApprovalHistoryService = timesheetApprovalHistoryService;
        }

        public override async Task<ServiceEntityResponse<TimesheetDetailsDto>> GetEntityAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetTimesheetQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimesheetDetailsDto>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetAdminAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetTimesheetAdminQuery(_context, id);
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

                return ResponseEntity(_mapper.Map<TimesheetDetailsDto>(queryResult.Result));
            }
            catch(Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<TimesheetDetailsDto>> GetTimesheetsAsync(DbRequest request)
        {
            try
            {
                var queryRequest = new GetTimesheetsQuery(request, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseCollectionError<TimesheetDetailsDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<TimesheetDetailsDto>>(queryResult.Result), queryResult.TotalCount);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<TimesheetDetailsDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetByDateAsync(string dateString)
        {
            try
            {
                var offsetDateTime = NodatimeUtility.ConvertDateStringToInstant(dateString);
                var request = new GetTimesheetByDateQuery(offsetDateTime, _context);
                var result = await request.ExecuteQueryAsync();
                if (result.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimesheetDetailsDto>(result.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> SaveTimesheetAsync(TimesheetSaveDto payload)
        {
            try
            {
                var responseId = Guid.Empty;
                var timesheet = new DataLayer.Timesheet();

                if (!Equals(payload.Id, Guid.Empty))
                {
                    var query = new GetTimesheetQuery(_context, payload.Id);
                    var result = await query.ExecuteQueryAsync();
                    if (result.Failed)
                        return null;

                    timesheet = result.Result;
                    timesheet.TimesheetApprovalHistories = timesheet.TimesheetApprovalHistories.ToList();
                    timesheet.TimesheetDailies = timesheet.TimesheetDailies.Select(a =>
                    {
                        a.TimesheetEntries = a.TimesheetEntries.ToList();
                        return a;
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
                timesheet.ApprovalSequenceNumber = 0;
                timesheet.Status = ApprovalStatus.NotSubmitted;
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
                    var updateRequest = new UpdateEntityCommand<DataLayer.Timesheet>(_context, timesheet);
                    var updateResult = await updateRequest.ExecuteAsync();
                    if (updateResult.Failed)
                    {
                        var error = new ErrorBase() {
                            Code = ErrorCode.DatabaseError,
                            Message = Resource.GetString(TimesheetResource.TimesheetUpdateError)
                        };
                        return ResponseEntityError<TimesheetDetailsDto>(error);
                    }
                    responseId = updateResult.Result.Id;
                }
                else
                {
                    var createRequest = new CreateEntityCommand<DataLayer.Timesheet>(_context, timesheet);
                    var createResult = await createRequest.ExecuteAsync();
                    if (createResult.Failed)
                    {
                        var error = new ErrorBase() {
                            Code = ErrorCode.DatabaseError,
                            Message = Resource.GetString(TimesheetResource.TimesheetCreationError)
                        };
                        return ResponseEntityError<TimesheetDetailsDto>(error);
                    }
                    responseId = createResult.Result.Id;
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
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }
        }

        DataLayer.Timesheet MapTimesheet(TimesheetSaveDto source, DataLayer.Timesheet destination)
        {
            if (source.Id != Guid.Empty)
            {
                // Map existing Timesheet Dailies
                var dailies = source.TimesheetDailies.Where(daily => daily.Id != Guid.Empty).Select(dailyDto =>
                {
                    // Map existing Timesheet Entities
                    var daily = destination.TimesheetDailies.FirstOrDefault(loopDaily => loopDaily.Id == dailyDto.Id);
                    var entries = dailyDto.TimesheetEntries.Where(entry => entry.Id != Guid.Empty).Select(entryDto =>
                    {
                        var entry = daily.TimesheetEntries.FirstOrDefault(loopEntry => loopEntry.Id == entryDto.Id);
                        _mapper.Map(entryDto, entry);
                        return entry;
                    }).ToList();

                    // Map Timesheet Daily - Add Mapped non-existing Timesheet Entities 
                    _mapper.Map(dailyDto, daily);
                    entries.AddRange(_mapper.Map<List<TimesheetEntry>>(dailyDto.TimesheetEntries.Where(entry => entry.Id == Guid.Empty)));

                    // Re-assign Timesheet Entities
                    daily.TimesheetEntries = entries;
                    return daily;
                }).ToList();

                // Map Timesheet - Add Mapped non-existing Timesheet Dailies
                _mapper.Map(source, destination);
                dailies.AddRange(_mapper.Map<List<TimesheetDaily>>(source.TimesheetDailies.Where(daily => daily.Id == Guid.Empty)));

                // Re-assign Timesheet Dailies
                destination.TimesheetDailies = dailies;
            }
            else
                _mapper.Map(source, destination);

            return destination;
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> SubmitTimesheetAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetTimesheetQuery(_context, id);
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
                    return ResponseUnprocessableEntity<TimesheetDetailsDto>(Resource.GetString(CoreResource.EntityNotFound, id));

                if (queryResult.Result.Status != ApprovalStatus.NotSubmitted &&
                    queryResult.Result.Status != ApprovalStatus.Reopened)
                        return ResponseUnprocessableEntity<TimesheetDetailsDto>(
                            Resource.GetString(TimesheetResource.SubmitUnopenedError, queryResult.Result.Status));

                queryResult.Result.Status = ApprovalStatus.WaitingForApproval;
                queryResult.Result.ApprovalSequenceNumber = 1;
                var updateRequest = new UpdateEntityCommand<DataLayer.Timesheet>(_context, queryResult.Result);
                var updateResult = await updateRequest.ExecuteAsync();
                if (updateResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(TimesheetResource.TimesheetUpdateError)
                    };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }

                var history = new TimesheetApprovalHistoryCreateDto()
                {
                    ApproverId = null,
                    Comment = string.Empty,
                    TimesheetId = id,
                    Status = ApprovalStatus.Submitted,
                    ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                };

                var response = await _timesheetApprovalHistoryService.CreateEntityAsync(history);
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
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> ReopenTimesheetAsync(Guid id, TimesheetReopenDto reopenPayload)
        {
            try
            {
                var queryRequest = new GetTimesheetQuery(_context, id);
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
                    return ResponseUnprocessableEntity<TimesheetDetailsDto>(Resource.GetString(CoreResource.EntityNotFound, id));

                if (!new [] { ApprovalStatus.Approved, ApprovalStatus.Rejected, ApprovalStatus.WaitingForApproval }
                    .Contains(queryResult.Result.Status))
                {
                    return ResponseUnprocessableEntity<TimesheetDetailsDto>(
                        Resource.GetString(TimesheetResource.ReopenApprovedError, queryResult.Result.Status));
                }

                queryResult.Result.Status = ApprovalStatus.Reopened;
                queryResult.Result.ApprovalSequenceNumber = 0;
                var updateRequest = new UpdateEntityCommand<DataLayer.Timesheet>(_context, queryResult.Result);
                var updateResult = await updateRequest.ExecuteAsync();
                if (updateResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(TimesheetResource.TimesheetUpdateError)
                    };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }

                var history = new TimesheetApprovalHistoryCreateDto()
                {
                    ApproverId = null,
                    Comment = reopenPayload.Comment,
                    TimesheetId = id,
                    Status = ApprovalStatus.Reopened,
                    ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                };

                var response = await _timesheetApprovalHistoryService.CreateEntityAsync(history);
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
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> ApproveTimesheetAsync(Guid id, TimesheetApproveDto approvePayload)
        {
            try
            {
                var queryRequest = new GetTimesheetForApprovalQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }

                if (queryResult.Result == null)
                    return ResponseUnprocessableEntity<TimesheetDetailsDto>(Resource.GetString(CoreResource.EntityNotFound, id));

                if (queryResult.Result.Status != ApprovalStatus.WaitingForApproval)
                    return ResponseUnprocessableEntity<TimesheetDetailsDto>(
                        Resource.GetString(TimesheetResource.ApproveError, queryResult.Result.Status));

                queryResult.Result.ApprovalSequenceNumber = approvePayload.ApproverSequenceNumber + 1;
                queryResult.Result.Status = approvePayload.IsFinalApprover ? ApprovalStatus.Approved : ApprovalStatus.WaitingForApproval;

                var updateRequest = new UpdateEntityCommand<DataLayer.Timesheet>(_context, queryResult.Result);
                var updateResult = await updateRequest.ExecuteAsync();
                if (updateResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimesheetResource.TimesheetUpdateError) };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }

                var history = new TimesheetApprovalHistoryCreateDto()
                {
                    ApproverId = approvePayload.ApproverId,
                    Comment = approvePayload.StatusUpdate.Comment,
                    TimesheetId = id,
                    Status = ApprovalStatus.Approved,
                    ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                };

                var response = await _timesheetApprovalHistoryService.CreateEntityAsync(history);
                if (!response.IsSuccessful)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimesheetResource.TimesheetApprovalHistoryCreationError) };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }

                return await GetTimesheetAdminAsync(id);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> RejectTimesheetAsync(Guid id, TimesheetRejectDto rejectPayload)
        {
            try
            {
                var queryRequest = new GetTimesheetForApprovalQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }

                if (queryResult.Result == null)
                    return ResponseUnprocessableEntity<TimesheetDetailsDto>(Resource.GetString(CoreResource.EntityNotFound, id));

                if (queryResult.Result.Status != ApprovalStatus.WaitingForApproval)
                    return ResponseUnprocessableEntity<TimesheetDetailsDto>(
                        Resource.GetString(TimesheetResource.RejectError, queryResult.Result.Status));

                queryResult.Result.Status = ApprovalStatus.Rejected;

                var updateRequest = new UpdateEntityCommand<DataLayer.Timesheet>(_context, queryResult.Result);
                var updateResult = await updateRequest.ExecuteAsync();
                if (updateResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimesheetResource.TimesheetUpdateError) };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }

                var history = new TimesheetApprovalHistoryCreateDto()
                {
                    ApproverId = rejectPayload.ApproverId,
                    Comment = rejectPayload.StatusUpdate.Comment,
                    TimesheetId = id,
                    Status = ApprovalStatus.Rejected,
                    ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                };

                var response = await _timesheetApprovalHistoryService.CreateEntityAsync(history);
                if (!response.IsSuccessful)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimesheetResource.TimesheetApprovalHistoryCreationError) };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }

                return await GetTimesheetAdminAsync(id);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<TimesheetDetailsDto>> GetApprovalQueueSummaryAsync(DbRequest request, ApprovalPathSummaryListDto payload)
        {
            try
            {
                var query = new GetTimesheetsForApprovalQuery(_context, request, payload);
                var response = await query.ExecuteQueryAsync();
                if (response.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseCollectionError<TimesheetDetailsDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<TimesheetDetailsDto>>(response.Result), response.TotalCount);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<TimesheetDetailsDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<TimesheetDetailsDto>> GetApprovalQueueAsync(DbRequest request, ApprovalPathSummaryListDto payload)
        {
            try
            {
                var query = new GetTimesheetsForPathApprovalQuery(_context, request, payload);
                var response = await query.ExecuteQueryAsync();
                if(response.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseCollectionError<TimesheetDetailsDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<TimesheetDetailsDto>>(response.Result), response.TotalCount);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<TimesheetDetailsDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetStatisticsDto>> GetApprovalStatisticsAsync(Guid approverId, DbRequest request, ApprovalPathSummaryListDto pathSummaryList)
        {
            try
            {
                var query = new GetTimesheetApprovalStatisticsQuery(_context, approverId, request, pathSummaryList);
                var result = await query.PerformQueryAsync();

                var myPending = await GetApprovalQueueSummaryAsync(request, pathSummaryList);
                result.Pendings = myPending.TotalCount;

                var allPending = await GetApprovalQueueAsync(request, pathSummaryList);
                result.PendingOthers = allPending.Data
                    .Count(allPendingTimesheet =>
                    !myPending.Data.Any(myPendingTimesheet => myPendingTimesheet.Id == allPendingTimesheet.Id));

                return ResponseEntity(result);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetStatisticsDto>(error);
            }
        }
    }
}

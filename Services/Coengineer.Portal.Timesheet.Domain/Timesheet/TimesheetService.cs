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
    public class TimesheetService : EntityService, ITimesheetService
    {
        private readonly TimesheetsDbContext _context;
        private readonly IMapper _mapper;

        public TimesheetService(
            TimesheetsDbContext context,
            IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetAsync(Guid id)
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

                var entityPayload = await MapTimesheetEntryToTimesheet(payload);
                if (entityPayload == null)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }

                if (entityPayload.Id != Guid.Empty)
                {
                    var updateRequest = new UpdateTimesheetCommand(_context, entityPayload);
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
                    var createRequest = new CreateTimesheetCommand(_context, entityPayload);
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

                return await GetTimesheetAsync(responseId);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }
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

                queryResult.Result.Status = ApprovalStatus.WaitingForApproval;
                queryResult.Result.ApprovalSequenceNumber = 1;
                var updateRequest = new UpdateTimesheetCommand(_context, queryResult.Result);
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

                var historyService = new TimesheetApprovalHistoryService(_context, _mapper);
                var response = await historyService.CreateTimesheetApprovalHistoryAsync(history);
                if (!response.IsSuccessful)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(TimesheetResource.TimesheetApprovalHistoryCreationError)
                    };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }

                return await GetTimesheetAsync(id);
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

                queryResult.Result.Status = ApprovalStatus.Reopened;
                queryResult.Result.ApprovalSequenceNumber = 1;
                var updateRequest = new UpdateTimesheetCommand(_context, queryResult.Result);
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

                var historyService = new TimesheetApprovalHistoryService(_context, _mapper);
                var response = await historyService.CreateTimesheetApprovalHistoryAsync(history);
                if (!response.IsSuccessful)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(TimesheetResource.TimesheetApprovalHistoryCreationError)
                    };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }

                return await GetTimesheetAsync(id);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }
        }

        private async Task<DataLayer.Timesheet> MapTimesheetEntryToTimesheet(TimesheetSaveDto entry)
        {
            var timesheet = new DataLayer.Timesheet();
            var timesheetDailiesForDeletion = new List<TimesheetDaily>();
            var timesheetEntriesForDeletion = new List<TimesheetEntry>();

            var query = new GetTimesheetByReferenceId(entry.ReferenceId, _context);
            var result = await query.ExecuteQueryAsync();
            if (result.Failed)
                return null;

            _mapper.Map(entry, timesheet);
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

            if (result.Result == null)
            {
                timesheet.Id = Guid.Empty;
                timesheet.TimesheetDailies = timesheet.TimesheetDailies.Select(daily =>
                {
                    daily.Id = Guid.Empty;
                    daily.TimesheetEntries = daily.TimesheetEntries.Select(entry =>
                    {
                        entry.Id = Guid.Empty;
                        return entry;
                    }).ToList();
                    return daily;
                }).ToList();
            }
            else
            {
                timesheet.Id = result.Result.Id;
                timesheet.TimesheetDailies = timesheet.TimesheetDailies.Select(daily =>
                {
                    var referedDaily = result.Result.TimesheetDailies.FirstOrDefault(dbDaily => dbDaily.ReferenceId.Equals(daily.ReferenceId));
                    if (referedDaily == null)
                    {
                        daily.Id = Guid.Empty;
                        daily.TimesheetEntries = daily.TimesheetEntries.Select(entry =>
                        {
                            entry.Id = Guid.Empty;
                            return entry;
                        }).ToList();
                    }
                    else
                    {
                        daily.Id = referedDaily.Id;
                        daily.TimesheetEntries = daily.TimesheetEntries.Select(entry =>
                        {
                            var referedEntry = referedDaily.TimesheetEntries.FirstOrDefault(dbEntry => dbEntry.ReferenceId.Equals(entry.ReferenceId));
                            entry.Id = (referedEntry == null) ? Guid.Empty : referedEntry.Id;

                            return entry;
                        }).ToList();

                        timesheetEntriesForDeletion.AddRange(referedDaily.TimesheetEntries.Where(entry1 => !daily.TimesheetEntries.Any(entry2 => entry2.ReferenceId == entry1.ReferenceId)));
                    }

                    return daily;
                }).ToList();

                timesheetDailiesForDeletion.AddRange(result.Result.TimesheetDailies.Where(daily1 => !timesheet.TimesheetDailies.Any(daily2 => daily2.ReferenceId == daily1.ReferenceId)));

                if (timesheetDailiesForDeletion.Count() > 0)
                {
                    var dailyDeletionQuery = new DeleteTimesheetDailiesCommand(_context, timesheetDailiesForDeletion);
                    var dailyDeletionResult = await dailyDeletionQuery.ExecuteAsync();
                    if (dailyDeletionResult.Failed)
                        return null;
                }

                if (timesheetEntriesForDeletion.Count() > 0)
                {
                    var entryDeletionQuery = new DeleteTimesheetEntriesCommand(_context, timesheetEntriesForDeletion);
                    var entryDeletionResult = await entryDeletionQuery.ExecuteAsync();
                    if (entryDeletionResult.Failed)
                        return null;
                }
            }

            return timesheet;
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

                queryResult.Result.ApprovalSequenceNumber = approvePayload.ApproverSequenceNumber + 1;
                queryResult.Result.Status = approvePayload.IsFinalApprover ? ApprovalStatus.Approved : ApprovalStatus.WaitingForApproval;

                var updateRequest = new UpdateTimesheetCommand(_context, queryResult.Result);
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

                var historyService = new TimesheetApprovalHistoryService(_context, _mapper);
                var response = await historyService.CreateTimesheetApprovalHistoryAsync(history);
                if (!response.IsSuccessful)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimesheetResource.TimesheetApprovalHistoryCreationError) };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }

                return await GetTimesheetAsync(id);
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

                queryResult.Result.Status = ApprovalStatus.Rejected;

                var updateRequest = new UpdateTimesheetCommand(_context, queryResult.Result);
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

                var historyService = new TimesheetApprovalHistoryService(_context, _mapper);
                var response = await historyService.CreateTimesheetApprovalHistoryAsync(history);
                if (!response.IsSuccessful)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimesheetResource.TimesheetApprovalHistoryCreationError) };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }

                return await GetTimesheetAsync(id);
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
    }
}

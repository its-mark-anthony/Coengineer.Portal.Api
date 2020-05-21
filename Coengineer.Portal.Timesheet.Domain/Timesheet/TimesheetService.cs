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
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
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

        public async Task<ServiceCollectionResponse<TimesheetDto>> GetTimesheetsAsync(DbRequest request)
        {
            try
            {
                var queryRequest = new GetTimesheetsQuery(request, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseCollectionError<TimesheetDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<TimesheetDto>>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<TimesheetDto>(error);
            }
        }



        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> SaveTimesheetAsync(TimesheetProcessEntryDto dto)
        {
            try
            {
                var responseId = Guid.Empty;

                if (dto.Id != Guid.Empty)
                {
                    var queryRequest = new GetTimesheetQuery(_context, dto.Id);
                    var queryResult = await queryRequest.ExecuteQueryAsync();
                    if (queryResult.Failed)
                    {
                        var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                        return ResponseEntityError<TimesheetDetailsDto>(error);
                    }

                    var payload = MapTimesheetEntryToTimesheet(dto);
                    var updateRequest = new UpdateTimesheetCommand(payload, _context);
                    var updateResult = await updateRequest.ExecuteAsync();
                    if (updateResult.Failed)
                    {
                        var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimesheetResource.TimesheetUpdateError) };
                        return ResponseEntityError<TimesheetDetailsDto>(error);
                    }
                    responseId = updateResult.Result.Id;
                }
                else
                {
                    var payload = MapTimesheetEntryToTimesheet(dto);
                    var createRequest = new CreateTimesheetCommand(_context, payload);
                    var createResult = await createRequest.ExecuteAsync();

                    if (createResult.Failed)
                    {
                        var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimesheetResource.TimesheetCreationError) };
                        return ResponseEntityError<TimesheetDetailsDto>(error);
                    }

                    responseId = createResult.Result.Id;
                }

                return await GetTimesheetAsync(responseId);
            }
            catch(Exception ex)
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
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }

                queryResult.Result.Status = (int)ApprovalStatus.WaitingForApproval;
                var updateRequest = new UpdateTimesheetCommand(queryResult.Result, _context);
                var updateResult = await updateRequest.ExecuteAsync();
                if (updateResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimesheetResource.TimesheetUpdateError) };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }

                var history = new TimesheetApprovalHistoryCreateDto() {
                    ApproverId = null,
                    Comment = string.Empty,
                    TimesheetId = id,
                    Status = ApprovalStatus.WaitingForApproval,
                    ApprovedOn = DateTime.UtcNow.ToLocalDateTime()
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

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> ReopenTimesheetAsync(Guid id, string comment)
        {
            try
            {
                var queryRequest = new GetTimesheetQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }

                queryResult.Result.Status = (int)ApprovalStatus.Reopened;
                var updateRequest = new UpdateTimesheetCommand(queryResult.Result, _context);
                var updateResult = await updateRequest.ExecuteAsync();
                if (updateResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimesheetResource.TimesheetUpdateError) };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }

                var history = new TimesheetApprovalHistoryCreateDto()
                {
                    ApproverId = null,
                    Comment = comment,
                    TimesheetId = id,
                    Status = ApprovalStatus.Reopened,
                    ApprovedOn = DateTime.UtcNow.ToLocalDateTime()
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

        private DataLayer.Timesheet MapTimesheetEntryToTimesheet(TimesheetProcessEntryDto entry)
        {
            var timesheetDto = new DataLayer.Timesheet();

            _mapper.Map(entry, timesheetDto);
            timesheetDto.ApprovalSequenceNumber = 0;
            timesheetDto.Status = (int)ApprovalStatus.NotSubmitted;
            timesheetDto.DateFrom = timesheetDto.TimesheetDailies.OrderBy(a => a.DateEntry).Select(a => a.DateEntry).FirstOrDefault();
            timesheetDto.DateTo = timesheetDto.TimesheetDailies.OrderByDescending(a => a.DateEntry).Select(a => a.DateEntry).FirstOrDefault();

            return timesheetDto;
        }
    }
}

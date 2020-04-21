using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Shared.Properties;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Domain
{
    public class TimesheetDailyService : EntityService, ITimesheetDailyService
    {
        private readonly TimesheetsDbContext _context;
        private readonly IMapper _mapper;

        public TimesheetDailyService(TimesheetsDbContext context,
                                     IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceEntityResponse<TimesheetDailyDetailsDto>> GetTimesheetDailyAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetTimesheetDailyQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
                    return ResponseEntityError<TimesheetDailyDetailsDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimesheetDailyDetailsDto>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetDailyDetailsDto>(error);
            }
        }


        public async Task<ServiceCollectionResponse<TimesheetDailyDto>> GetTimesheetDailiesAsync()
        {
            try
            {
                var queryRequest = new GetTimesheetDailiesQuery(_context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
                    return ResponseCollectionError<TimesheetDailyDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<TimesheetDailyDto>>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<TimesheetDailyDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<TimesheetDailyDto>> SearchTimesheetDailiesAsync(DbRequest request)
        {
            try
            {
                var queryRequest = new GetTimesheetDailiesQuery(_context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
                    return ResponseCollectionError<TimesheetDailyDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<TimesheetDailyDto>>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<TimesheetDailyDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDailyDto>> CreateTimesheetDailyAsync(TimesheetDailyCreateDto timesheetDaily)
        { 
            try
            {
                var payload = _mapper.Map<TimesheetDaily>(timesheetDaily);
                var createRequest = new CreateTimesheetDailyCommand(_context, payload);
                var createResult = await createRequest.ExecuteAsync();

                if (createResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.TimesheetDailyCreationError };
                    return ResponseEntityError<TimesheetDailyDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimesheetDailyDto>(createResult.Result));
            }
            catch(Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = ex.Message };
                return ResponseEntityError<TimesheetDailyDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDailyDto>> UpdateTimesheetDailyAsync(Guid id, TimesheetDailyUpdateDto timesheetDaily)
        {
            try
            {
                var queryRequest = new GetTimesheetDailyQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
                    return ResponseEntityError<TimesheetDailyDto>(error);
                }

                _mapper.Map(timesheetDaily, queryResult.Result);
                var updateRequest = new UpdateTimesheetDailyCommand(queryResult.Result, _context);
                var updateResult = await updateRequest.ExecuteAsync();

                if (updateResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.TimesheetDailyUpdateError };
                    return ResponseEntityError<TimesheetDailyDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimesheetDailyDto>(updateResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = ex.Message };
                return ResponseEntityError<TimesheetDailyDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDailyDto>> DeleteTimesheetDailyAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetTimesheetDailyQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
                    return ResponseEntityError<TimesheetDailyDto>(error);
                }

                var payload = new TimesheetDaily() { Id = queryResult.Result.Id, IsDeleted = true };
                var deleteRequest = new DeleteTimesheetDailyCommand(payload, _context);
                var deleteResult = await deleteRequest.ExecuteAsync();

                if (deleteResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.TimesheetDailyDeletionError };
                    return ResponseEntityError<TimesheetDailyDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimesheetDailyDto>(deleteResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = ex.Message };
                return ResponseEntityError<TimesheetDailyDto>(error);
            }
        }
    }
}

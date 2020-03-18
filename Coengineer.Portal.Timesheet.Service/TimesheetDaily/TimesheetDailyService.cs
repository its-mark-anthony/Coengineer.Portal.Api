using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Shared.Properties;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Service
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

        public async Task<ServiceCollectionResponse<TimesheetDailyDto>> GetTimesheetDailies(DbRequest request)
        {
            try
            {
                var queryRequest = new GetTimesheetDailiesQuery(_context, request);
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

        public async Task<ServiceEntityResponse<TimesheetDailyDto>> GetTimesheetDaily(Guid id)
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

                return ResponseEntity(_mapper.Map<TimesheetDailyDto>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetDailyDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDailyDto>> CreateTimesheetDaily(TimesheetDailyCreateDto timesheetDaily)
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

        public async Task<ServiceEntityResponse<TimesheetDailyDto>> UpdateTimesheetDaily(Guid id, TimesheetDailyUpdateDto timesheetDaily)
        {
            try
            {
                var payload = _mapper.Map<TimesheetDaily>(timesheetDaily);
                var updateRequest = new UpdateTimesheetDailyCommand(id, _mapper, payload, _context);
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

        public async Task<ServiceEntityResponse<TimesheetDailyDto>> DeleteTimesheetDaily(Guid id)
        {
            try
            {
                var deleteRequest = new DeleteTimesheetDailyCommand(id, _context);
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

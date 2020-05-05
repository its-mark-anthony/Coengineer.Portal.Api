using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Domain
{ 
    public class TimesheetEntryService : EntityService, ITimesheetEntryService
    {
        private readonly TimesheetsDbContext _context;
        private readonly IMapper _mapper;

        public TimesheetEntryService(TimesheetsDbContext context,
                                     IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceEntityResponse<TimesheetEntryDetailsDto>> GetTimesheetEntryAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetTimesheetEntryQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<TimesheetEntryDetailsDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimesheetEntryDetailsDto>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetEntryDetailsDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<TimesheetEntryDto>> GetTimesheetEntriesAsync()
        {
            try
            {
                var queryRequest = new GetTimesheetEntriesQuery(_context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseCollectionError<TimesheetEntryDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<TimesheetEntryDto>>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<TimesheetEntryDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<TimesheetEntryDto>> SearchTimesheetEntriesAsync(DbRequest request)
        {
            try
            {
                var queryRequest = new GetTimesheetEntriesQuery(_context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseCollectionError<TimesheetEntryDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<TimesheetEntryDto>>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<TimesheetEntryDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetEntryDto>> CreateTimesheetEntryAsync(TimesheetEntryCreateDto timesheetEntry)
        {
            try
            {
                var payload = _mapper.Map<TimesheetEntry>(timesheetEntry);
                var createRequest = new CreateTimesheetEntryCommand(_context, payload);
                var createResult = await createRequest.ExecuteAsync();

                if (createResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimesheetResource.TimesheetEntryCreationError) };
                    return ResponseEntityError<TimesheetEntryDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimesheetEntryDto>(createResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetEntryDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetEntryDto>> UpdateTimesheetEntryAsync(Guid id, TimesheetEntryUpdateDto timesheetEntry)
        {
            try
            {
                var queryRequest = new GetTimesheetEntryQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<TimesheetEntryDto>(error);
                }

                _mapper.Map(timesheetEntry, queryResult.Result);
                var updateRequest = new UpdateTimesheetEntryCommand(queryResult.Result, _context);
                var updateResult = await updateRequest.ExecuteAsync();

                if (updateResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimesheetResource.TimesheetEntryUpdateError) };
                    return ResponseEntityError<TimesheetEntryDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimesheetEntryDto>(updateResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetEntryDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetEntryDto>> DeleteTimesheetEntryAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetTimesheetEntryQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<TimesheetEntryDto>(error);
                }

                var deleteRequest = new DeleteTimesheetEntryCommand(queryResult.Result, _context);
                var deleteResult = await deleteRequest.ExecuteAsync();

                if (deleteResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimesheetResource.TimesheetEntryDeletionError) };
                    return ResponseEntityError<TimesheetEntryDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimesheetEntryDto>(deleteResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetEntryDto>(error);
            }
        }
    }
}

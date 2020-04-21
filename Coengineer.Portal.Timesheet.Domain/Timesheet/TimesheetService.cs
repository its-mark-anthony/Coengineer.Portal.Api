using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Shared.Properties;
using Coengineer.Portal.Timesheet.DataLayer;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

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
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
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

        public async Task<ServiceCollectionResponse<TimesheetDto>> GetTimesheetsAsync()
        {
            try
            {
                var queryRequest = new GetTimesheetsQuery(_context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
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

        public async Task<ServiceCollectionResponse<TimesheetDto>> SearchTimesheetsAsync(DbRequest request)
        {
            try
            {
                var queryRequest = new GetTimesheetsQuery(_context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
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

        public async Task<ServiceEntityResponse<TimesheetDto>> CreateTimesheetAsync(TimesheetCreateDto createEntity)
        {
            try
            {
                var payload = _mapper.Map<DataLayer.Timesheet>(createEntity);
                var createRequest = new CreateTimesheetCommand(_context, payload);
                var createResult = await createRequest.ExecuteAsync();

                if (createResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.TimesheetCreationError };
                    return ResponseEntityError<TimesheetDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimesheetDto>(createResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDto>> UpdateTimesheetAsync(Guid id, TimesheetUpdateDto updateEntity)
        {
            try
            {
                var queryRequest = new GetTimesheetQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
                    return ResponseEntityError<TimesheetDto>(error);
                }

                _mapper.Map(updateEntity, queryResult.Result);
                var updateRequest = new UpdateTimesheetCommand(queryResult.Result, _context);
                var updateResult = await updateRequest.ExecuteAsync();

                if (updateResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.TimesheetUpdateError };
                    return ResponseEntityError<TimesheetDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimesheetDto>(updateResult.Result));
            }
            catch(Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDto>> DeleteTimesheetAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetTimesheetQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
                    return ResponseEntityError<TimesheetDto>(error);
                }

                var payload = new DataLayer.Timesheet() { Id = queryResult.Result.Id, IsDeleted = true };
                var deleteRequest = new DeleteTimesheetCommand(payload, _context);
                var deleteResult = await deleteRequest.ExecuteAsync();

                if (deleteResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.TimesheetDeletionError };
                    return ResponseEntityError<TimesheetDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimesheetDto>(deleteResult.Result));
            }
            catch(Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetDto>(error);
            }
        }
    }
}

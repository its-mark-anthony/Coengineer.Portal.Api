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
    public class TimesheetApprovalHistoryService : EntityService, ITimesheetApprovalHistoryService
    {
        private readonly TimesheetsDbContext _context;
        private readonly IMapper _mapper;

        public TimesheetApprovalHistoryService(TimesheetsDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceEntityResponse<TimesheetApprovalHistoryDetailsDto>> GetTimesheetApprovalHistoryAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetTimesheetApprovalHistoryQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<TimesheetApprovalHistoryDetailsDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimesheetApprovalHistoryDetailsDto>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetApprovalHistoryDetailsDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<TimesheetApprovalHistoryDto>> GetAllTimesheetApprovalHistoriesAsync()
        {
            try
            {
                var queryRequest = new GetTimesheetApprovalHistoriesQuery(_context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseCollectionError<TimesheetApprovalHistoryDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<TimesheetApprovalHistoryDto>>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<TimesheetApprovalHistoryDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<TimesheetApprovalHistoryDto>> SearchTimesheetApprovalHistoriesAsync(DbRequest request)
        {
            // TODO: Replace this with an actual SearchQuery
            try
            {
                var queryRequest = new GetTimesheetApprovalHistoriesQuery(_context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseCollectionError<TimesheetApprovalHistoryDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<TimesheetApprovalHistoryDto>>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<TimesheetApprovalHistoryDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetApprovalHistoryDto>> CreateTimesheetApprovalHistoryAsync(TimesheetApprovalHistoryCreateDto createEntity)
        {
            try
            {
                var payload = _mapper.Map<TimesheetApprovalHistory>(createEntity);
                var createRequest = new CreateTimesheetApprovalHistoryCommand(payload, _context);
                var createResult = await createRequest.ExecuteAsync();

                if (createResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimesheetResource.TimesheetApprovalHistoryCreationError) };
                    return ResponseEntityError<TimesheetApprovalHistoryDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimesheetApprovalHistoryDto>(createResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetApprovalHistoryDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetApprovalHistoryDto>> UpdateTimesheetApprovalHistoryAsync(Guid id, TimesheetApprovalHistoryUpdateDto updateEntity)
        {
            try
            {
                var queryRequest = new GetTimesheetApprovalHistoryQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<TimesheetApprovalHistoryDto>(error);
                }

                _mapper.Map(updateEntity, queryResult.Result);
                var updateRequest = new UpdateTimesheetApprovalHistoryCommand(queryResult.Result, _context);
                var updateResult = await updateRequest.ExecuteAsync();

                if (updateResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimesheetResource.TimesheetApprovalHistoryUpdateError) };
                    return ResponseEntityError<TimesheetApprovalHistoryDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimesheetApprovalHistoryDto>(updateResult.Result));
            }
            catch(Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetApprovalHistoryDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetApprovalHistoryDto>> DeleteTimesheetApprovalHistoryAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetTimesheetApprovalHistoryQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<TimesheetApprovalHistoryDto>(error);
                }

                var deleteRequest = new DeleteTimesheetApprovalHistoryCommand(queryResult.Result, _context);
                var deleteResult = await deleteRequest.ExecuteAsync();

                if (deleteResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimesheetResource.TimesheetApprovalHistoryDeletionError) };
                    return ResponseEntityError<TimesheetApprovalHistoryDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimesheetApprovalHistoryDto>(deleteResult.Result));
            }
            catch(Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetApprovalHistoryDto>(error);
            }
        }
    }
}

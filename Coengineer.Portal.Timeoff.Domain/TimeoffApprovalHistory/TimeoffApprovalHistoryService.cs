using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Timeoff.DataLayer;

namespace Coengineer.Portal.Timeoff.Service
{
    public class TimeoffApprovalHistoryService : EntityService, ITimeoffApprovalHistoryService
    {
        private readonly TimeoffDbContext _context;
        private readonly IMapper _mapper;

        public TimeoffApprovalHistoryService(TimeoffDbContext context,
                              IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceEntityResponse<TimeoffApprovalHistoryDetailsDto>> GetTimeoffApprovalHistoryAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetTimeoffApprovalHistoryQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<TimeoffApprovalHistoryDetailsDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimeoffApprovalHistoryDetailsDto>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimeoffApprovalHistoryDetailsDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<TimeoffApprovalHistoryDto>> GetTimeoffApprovalHistoriesAsync(DbRequest request)
        {
            try
            {
                var queryRequest = new GetTimeoffApprovalHistoriesQuery(request, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseCollectionError<TimeoffApprovalHistoryDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<TimeoffApprovalHistoryDto>>(queryResult.Result), queryResult.TotalCount);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<TimeoffApprovalHistoryDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffApprovalHistoryDto>> CreateTimeoffApprovalHistoryAsync(TimeoffApprovalHistoryCreateDto createEntity)
        {
            try
            {
                var payload = _mapper.Map<TimeoffApprovalHistory>(createEntity);
                var createRequest = new CreateTimeoffApprovalHistory(payload, _context);
                var createResult = await createRequest.ExecuteAsync();

                if (createResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimeoffResource.TimeoffCreationError) };
                    return ResponseEntityError<TimeoffApprovalHistoryDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimeoffApprovalHistoryDto>(createResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimeoffApprovalHistoryDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffApprovalHistoryDto>> UpdateTimeoffApprovalHistoryAsync(Guid id, TimeoffApprovalHistoryUpdateDto updateEntity)
        {
            try
            {
                var queryRequest = new GetTimeoffApprovalHistoryQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<TimeoffApprovalHistoryDto>(error);
                }

                _mapper.Map(updateEntity, queryResult.Result);
                var updateRequest = new UpdateTimeoffApprovalHistoryCommand(queryResult.Result, _context);
                var updateResult = await updateRequest.ExecuteAsync();

                if (updateResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimeoffResource.TimeoffUpdateError) };
                    return ResponseEntityError<TimeoffApprovalHistoryDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimeoffApprovalHistoryDto>(updateResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimeoffApprovalHistoryDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffApprovalHistoryDto>> DeleteTimeoffApprovalHistoryAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetTimeoffApprovalHistoryQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<TimeoffApprovalHistoryDto>(error);
                }

                var deleteRequest = new DeleteTimeoffApprovalHistoryCommand(queryResult.Result, _context);
                var deleteResult = await deleteRequest.ExecuteAsync();

                if (deleteResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimeoffResource.TimeoffDeletionError) };
                    return ResponseEntityError<TimeoffApprovalHistoryDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimeoffApprovalHistoryDto>(deleteResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimeoffApprovalHistoryDto>(error);
            }
        }
    }
}

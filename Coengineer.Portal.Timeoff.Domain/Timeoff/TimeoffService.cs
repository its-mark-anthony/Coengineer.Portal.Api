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
    public class TimeoffService : EntityService, ITimeoffService
    {
        private readonly TimeoffDbContext _context;
        private readonly ITimeoffApprovalHistoryService _approvalHistoryService;
        private readonly IMapper _mapper;

        public TimeoffService(
            TimeoffDbContext context,
            ITimeoffApprovalHistoryService approvalHistoryService,
            IMapper mapper)
        {
            _context = context;
            _approvalHistoryService = approvalHistoryService;
            _mapper = mapper;
        }

        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> GetTimeoffAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetTimeoffQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<TimeoffDetailsDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimeoffDetailsDto>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<TimeoffDto>> GetTimeoffsAsync(DbRequest request)
        {
            try
            {
                var queryRequest = new GetTimeoffsQuery(request, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseCollectionError<TimeoffDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<TimeoffDto>>(queryResult.Result), queryResult.TotalCount);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<TimeoffDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffDto>> CreateTimeoffAsync(TimeoffCreateDto createEntity)
        {
            try
            {
                var payload = PreProcessPayload(_mapper.Map<DataLayer.Timeoff>(createEntity));
                var createRequest = new CreateTimeoffCommand(payload, _context);
                var createResult = await createRequest.ExecuteAsync();

                if (createResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimeoffResource.TimeoffCreationError) };
                    return ResponseEntityError<TimeoffDto>(error);
                }

                var history = new TimeoffApprovalHistoryCreateDto()
                {
                    ApproverId = null,
                    TimeoffId = createResult.Result.Id,
                    Status = ApprovalStatus.Submitted,
                    ApprovedOn = DateTime.UtcNow.ToLocalDateTime(),
                    Comment = string.Empty
                };

                var approvalHistoryResponse = await _approvalHistoryService.CreateTimeoffApprovalHistoryAsync(history);
                if (!approvalHistoryResponse.IsSuccessful)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimeoffResource.TimeoffApprovalHistoryCreationError) };
                    return ResponseEntityError<TimeoffDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimeoffDto>(createResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimeoffDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffDto>> UpdateTimeoffAsync(Guid id, TimeoffUpdateDto updateEntity)
        {
            try
            {
                var queryRequest = new GetTimeoffQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<TimeoffDto>(error);
                }

                _mapper.Map(updateEntity, queryResult.Result);
                queryResult.Result = PreProcessPayload(queryResult.Result);
                var updateRequest = new UpdateTimeoffCommand(queryResult.Result, _context);
                var updateResult = await updateRequest.ExecuteAsync();

                if (updateResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimeoffResource.TimeoffUpdateError) };
                    return ResponseEntityError<TimeoffDto>(error);
                }

                var history = new TimeoffApprovalHistoryCreateDto()
                {
                    ApproverId = null,
                    TimeoffId = queryResult.Result.Id,
                    Status = ApprovalStatus.Submitted,
                    ApprovedOn = DateTime.UtcNow.ToLocalDateTime(),
                    Comment = string.Empty
                };

                var approvalHistoryResponse = await _approvalHistoryService.CreateTimeoffApprovalHistoryAsync(history);
                if (!approvalHistoryResponse.IsSuccessful)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimeoffResource.TimeoffApprovalHistoryCreationError) };
                    return ResponseEntityError<TimeoffDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimeoffDto>(updateResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimeoffDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffDto>> CancelTimeoffAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetTimeoffQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<TimeoffDto>(error);
                }

                queryResult.Result.Status = (int)ApprovalStatus.Cancelled;

                var updateRequest = new UpdateTimeoffCommand(queryResult.Result, _context);
                var updateResult = await updateRequest.ExecuteAsync();
                if (updateResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimeoffResource.TimeoffUpdateError) };
                    return ResponseEntityError<TimeoffDto>(error);
                }

                var history = new TimeoffApprovalHistoryCreateDto()
                {
                    ApproverId = null,
                    TimeoffId = queryResult.Result.Id,
                    Status = ApprovalStatus.Cancelled,
                    ApprovedOn = DateTime.UtcNow.ToLocalDateTime(),
                    Comment = string.Empty
                };

                var approvalHistoryResponse = await _approvalHistoryService.CreateTimeoffApprovalHistoryAsync(history);
                if (!approvalHistoryResponse.IsSuccessful)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimeoffResource.TimeoffApprovalHistoryCreationError) };
                    return ResponseEntityError<TimeoffDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimeoffDto>(updateResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimeoffDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffDto>> DeleteTimeoffAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetTimeoffQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<TimeoffDto>(error);
                }

                var deleteRequest = new DeleteTimeoffCommand(queryResult.Result, _context);
                var deleteResult = await deleteRequest.ExecuteAsync();

                if (deleteResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimeoffResource.TimeoffDeletionError) };
                    return ResponseEntityError<TimeoffDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimeoffDto>(deleteResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimeoffDto>(error);
            }
        }

        private DataLayer.Timeoff PreProcessPayload(DataLayer.Timeoff timeoff)
        {
            timeoff.Status = (int)ApprovalStatus.WaitingForApproval;
            timeoff.ApprovalSequenceNumber = 0;

            return timeoff;
        }
    }
}

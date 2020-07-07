using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Timeoff.DataLayer;
using NodaTime;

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
                var queryRequest = new GetTimeoffQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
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

        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> GetTimeoffAdminAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetTimeoffAdminQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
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

        public async Task<ServiceCollectionResponse<TimeoffDetailsDto>> GetTimeoffsAsync(DbRequest request)
        {
            try
            {
                var queryRequest = new GetTimeoffsQuery(_context, request);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseCollectionError<TimeoffDetailsDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<TimeoffDetailsDto>>(queryResult.Result), queryResult.TotalCount);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<TimeoffDetailsDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> CreateTimeoffAsync(TimeoffCreateDto createEntity)
        {
            try
            {
                var payload = PreProcessPayload(_mapper.Map<DataLayer.Timeoff>(createEntity));
                var createRequest = new CreateTimeoffCommand(_context, payload);
                var createResult = await createRequest.ExecuteAsync();

                if (createResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(TimeoffResource.TimeoffCreationError)
                    };
                    return ResponseEntityError<TimeoffDetailsDto>(error);
                }

                var history = new TimeoffApprovalHistoryCreateDto()
                {
                    ApproverId = null,
                    TimeoffId = createResult.Result.Id,
                    Status = ApprovalStatus.Submitted,
                    ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                    Comment = string.Empty
                };

                var approvalHistoryResponse = await _approvalHistoryService.CreateTimeoffApprovalHistoryAsync(history);
                if (!approvalHistoryResponse.IsSuccessful)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(TimeoffResource.TimeoffApprovalHistoryCreationError)
                    };
                    return ResponseEntityError<TimeoffDetailsDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimeoffDetailsDto>(createResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> UpdateTimeoffAsync(Guid id, TimeoffUpdateDto updateEntity)
        {
            try
            {
                var queryRequest = new GetTimeoffQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<TimeoffDetailsDto>(error);
                }

                _mapper.Map(updateEntity, queryResult.Result);
                queryResult.Result = PreProcessPayload(queryResult.Result);
                var updateRequest = new UpdateTimeoffCommand(_context, queryResult.Result);
                var updateResult = await updateRequest.ExecuteAsync();

                if (updateResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(TimeoffResource.TimeoffUpdateError)
                    };
                    return ResponseEntityError<TimeoffDetailsDto>(error);
                }

                var history = new TimeoffApprovalHistoryCreateDto()
                {
                    ApproverId = null,
                    TimeoffId = queryResult.Result.Id,
                    Status = ApprovalStatus.Submitted,
                    ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                    Comment = string.Empty
                };

                var approvalHistoryResponse = await _approvalHistoryService.CreateTimeoffApprovalHistoryAsync(history);
                if (!approvalHistoryResponse.IsSuccessful)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(TimeoffResource.TimeoffApprovalHistoryCreationError)
                    };
                    return ResponseEntityError<TimeoffDetailsDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimeoffDetailsDto>(updateResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> CancelTimeoffAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetTimeoffQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<TimeoffDetailsDto>(error);
                }

                queryResult.Result.Status = ApprovalStatus.Cancelled;

                var updateRequest = new UpdateTimeoffCommand(_context, queryResult.Result);
                var updateResult = await updateRequest.ExecuteAsync();
                if (updateResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(TimeoffResource.TimeoffUpdateError)
                    };
                    return ResponseEntityError<TimeoffDetailsDto>(error);
                }

                var history = new TimeoffApprovalHistoryCreateDto()
                {
                    ApproverId = null,
                    TimeoffId = queryResult.Result.Id,
                    Status = ApprovalStatus.Cancelled,
                    ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                    Comment = string.Empty
                };

                var approvalHistoryResponse = await _approvalHistoryService.CreateTimeoffApprovalHistoryAsync(history);
                if (!approvalHistoryResponse.IsSuccessful)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(TimeoffResource.TimeoffApprovalHistoryCreationError)
                    };
                    return ResponseEntityError<TimeoffDetailsDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimeoffDetailsDto>(updateResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffDto>> DeleteTimeoffAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetTimeoffQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<TimeoffDto>(error);
                }

                var deleteRequest = new DeleteTimeoffCommand(_context, queryResult.Result);
                var deleteResult = await deleteRequest.ExecuteAsync();

                if (deleteResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(TimeoffResource.TimeoffDeletionError)
                    };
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
            timeoff.Status = ApprovalStatus.WaitingForApproval;
            timeoff.ApprovalSequenceNumber = 1;

            return timeoff;
        }

        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> ApproveTimeoffAsync(Guid id, TimeoffApproveDto approveDetails)
        {
            try
            {
                var queryRequest = new GetTimeoffForApprovalQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<TimeoffDetailsDto>(error);
                }

                queryResult.Result.ApprovalSequenceNumber = approveDetails.ApproverSequenceNumber + 1;
                queryResult.Result.Status = approveDetails.IsFinalApprover ? ApprovalStatus.Approved : ApprovalStatus.WaitingForApproval;

                var updateRequest = new UpdateTimeoffCommand(_context, queryResult.Result);
                var updateResult = await updateRequest.ExecuteAsync();
                if (updateResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(TimeoffResource.TimeoffUpdateError)
                    };
                    return ResponseEntityError<TimeoffDetailsDto>(error);
                }

                var history = new TimeoffApprovalHistoryCreateDto()
                {
                    ApproverId = approveDetails.ApproverId,
                    Comment = approveDetails.StatusUpdate.Comment,
                    TimeoffId = id,
                    Status = ApprovalStatus.Approved,
                    ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                };

                var response = await _approvalHistoryService.CreateTimeoffApprovalHistoryAsync(history);
                if (!response.IsSuccessful)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(TimeoffResource.TimeoffApprovalHistoryCreationError)
                    };
                    return ResponseEntityError<TimeoffDetailsDto>(error);
                }

                return await GetTimeoffAsync(id);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> RejectTimeoffAsync(Guid id, TimeoffRejectDto rejectDetails)
        {
            try
            {
                var queryRequest = new GetTimeoffForApprovalQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<TimeoffDetailsDto>(error);
                }

                queryResult.Result.ApprovalSequenceNumber = 1;
                queryResult.Result.Status = ApprovalStatus.Rejected;

                var updateRequest = new UpdateTimeoffCommand(_context, queryResult.Result);
                var updateResult = await updateRequest.ExecuteAsync();
                if (updateResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(TimeoffResource.TimeoffUpdateError)
                    };
                    return ResponseEntityError<TimeoffDetailsDto>(error);
                }

                var history = new TimeoffApprovalHistoryCreateDto()
                {
                    ApproverId = rejectDetails.ApproverId,
                    Comment = rejectDetails.StatusUpdate.Comment,
                    TimeoffId = id,
                    Status = ApprovalStatus.Rejected,
                    ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                };

                var response = await _approvalHistoryService.CreateTimeoffApprovalHistoryAsync(history);
                if (!response.IsSuccessful)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(TimeoffResource.TimeoffApprovalHistoryCreationError)
                    };
                    return ResponseEntityError<TimeoffDetailsDto>(error);
                }

                return await GetTimeoffAsync(id);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<TimeoffDetailsDto>> GetApprovalQueueSummaryAsync(
            DbRequest request,
            ApprovalPathSummaryListDto payload)
        {
            try
            {
                var query = new GetTimeoffsForApprovalQuery(_context, request, payload);
                var response = await query.ExecuteQueryAsync();
                if (response.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseCollectionError<TimeoffDetailsDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<TimeoffDetailsDto>>(response.Result), response.TotalCount);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<TimeoffDetailsDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<TimeoffDetailsDto>> GetApprovalQueueAsync(
            DbRequest request,
            ApprovalPathSummaryListDto payload)
        {
            try
            {
                var query = new GetTimeoffsForPathApprovalQuery(_context, request, payload);
                var response = await query.ExecuteQueryAsync();
                if (response.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseCollectionError<TimeoffDetailsDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<TimeoffDetailsDto>>(response.Result), response.TotalCount);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<TimeoffDetailsDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<decimal>> GetTimeoffDurationByDateRangeAsync(Guid userId, string dateFrom, string dateTo)
        {
            try
            {
                var dateFromInstant = NodatimeUtility.ConvertStringToInstant(dateFrom);
                var dateToInstant = NodatimeUtility.ConvertStringToInstant(dateTo);
                var query = new GetTimeoffDurationByDateRangeQuery(_context, userId, dateFromInstant, dateToInstant);
                var response = await query.PerformQueryAsync();

                return ResponseEntity(response);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<decimal>(error);
            }
        }
    }
}

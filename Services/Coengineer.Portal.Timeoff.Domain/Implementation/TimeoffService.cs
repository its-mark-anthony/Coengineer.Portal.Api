using System;
using System.Collections.Generic;
using System.Linq;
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
    public class TimeoffService
        : EntityServiceBase<TimeoffDbContext,
            DataLayer.Timeoff,
            TimeoffDto,
            TimeoffDetailsDto,
            TimeoffCreateDto,
            TimeoffUpdateDto,
            TimeoffsCriteria>, ITimeoffService
    {
        private readonly ITimeoffApprovalHistoryService _approvalHistoryService;

        public TimeoffService(
            TimeoffDbContext context,
            IMapper mapper,
            ITimeoffApprovalHistoryService approvalHistoryService)
                : base(context, mapper)
        {
            _approvalHistoryService = approvalHistoryService;
        }

        public override async Task<ServiceEntityResponse<TimeoffDetailsDto>> GetEntityAsync(Guid id)
        {
            var request = new DbRequest<TimeoffsCriteria>()
            {
                Criteria = new TimeoffsCriteria() { Id = id }
            };
            var queryRequest = new GetTimeoffQuery(DbContext, request);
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

            return ResponseEntity(Mapper.Map<TimeoffDetailsDto>(queryResult.Result));
        }

        public override async Task<ServiceCollectionResponse<TimeoffDto>> GetEntitiesAsync(
            DbRequest<TimeoffsCriteria> request)
        {
            request.Criteria.IncludeHistory = true;

            var queryRequest = new GetTimeoffsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();

            if (queryResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<TimeoffDto>(error);
            }

            return ResponseCollection(Mapper.Map<List<TimeoffDto>>(queryResult.Result), queryResult.TotalCount);
        }

        public override async Task<ServiceEntityResponse<TimeoffDetailsDto>> CreateEntityAsync(TimeoffCreateDto createEntity)
        {
            var isDateOverlap = await CheckTimeoffDateOverlap(Guid.NewGuid(), createEntity.DateFrom, createEntity.DateTo);
            if (isDateOverlap)
            {
                return ResponseUnprocessableEntity<TimeoffDetailsDto>(
                    Resource.GetString(CoreResource.UnprocessableEntityError));
            }

            var payload = PreProcessPayload(Mapper.Map<DataLayer.Timeoff>(createEntity));
            var createRequest = new CreateEntitiesCommand<DataLayer.Timeoff>(DbContext, payload);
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
                TimeoffId = createResult.Result.FirstOrDefault().Id,
                Status = ApprovalStatus.Submitted,
                ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Comment = string.Empty
            };

            var approvalHistoryResponse = await _approvalHistoryService.CreateEntityAsync(history);
            if (!approvalHistoryResponse.IsSuccessful)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(TimeoffResource.TimeoffApprovalHistoryCreationError)
                };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }

            return await GetEntityAsync(createResult.Result.FirstOrDefault().Id);
        }

        public override async Task<ServiceEntityResponse<TimeoffDetailsDto>> UpdateEntityAsync(Guid id, TimeoffUpdateDto updateEntity)
        {
            var isDateOverlap = await CheckTimeoffDateOverlap(id, updateEntity.DateFrom, updateEntity.DateTo);
            if (isDateOverlap)
            {
                return ResponseUnprocessableEntity<TimeoffDetailsDto>(
                    Resource.GetString(CoreResource.UnprocessableEntityError));
            }

            var request = new DbRequest<TimeoffsCriteria>()
            {
                Criteria = new TimeoffsCriteria() { Id = id }
            };
            var queryRequest = new GetTimeoffQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }

            if (queryResult.Result == null)
                return ResponseUnprocessableEntity<TimeoffDetailsDto>(Resource.GetString(CoreResource.EntityNotFound, id));

            Mapper.Map(updateEntity, queryResult.Result);
            queryResult.Result = PreProcessPayload(queryResult.Result);
            var updateRequest = new UpdateEntitiesCommand<DataLayer.Timeoff>(DbContext, queryResult.Result);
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

            var approvalHistoryResponse = await _approvalHistoryService.CreateEntityAsync(history);
            if (!approvalHistoryResponse.IsSuccessful)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(TimeoffResource.TimeoffApprovalHistoryCreationError)
                };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }

            return await GetEntityAsync(id);
        }

        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> CancelTimeoffAsync(Guid id)
        {
            var request = new DbRequest<TimeoffsCriteria>()
            {
                Criteria = new TimeoffsCriteria() { Id = id }
            };
            var queryRequest = new GetTimeoffQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }

            if (queryResult.Result == null)
                return ResponseUnprocessableEntity<TimeoffDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));

            queryResult.Result.Status = ApprovalStatus.Cancelled;

            var updateRequest = new UpdateEntitiesCommand<DataLayer.Timeoff>(DbContext, queryResult.Result);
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

            var approvalHistoryResponse = await _approvalHistoryService.CreateEntityAsync(history);
            if (!approvalHistoryResponse.IsSuccessful)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(TimeoffResource.TimeoffApprovalHistoryCreationError)
                };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }

            return await GetEntityAsync(id);
        }

        public override async Task<ServiceEntityResponse<TimeoffDetailsDto>> DeleteEntityAsync(Guid id)
        {
            var request = new DbRequest<TimeoffsCriteria>()
            {
                Criteria = new TimeoffsCriteria() { Id = id }
            };
            var queryRequest = new GetTimeoffQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }

            if (queryResult.Result == null)
                return ResponseUnprocessableEntity<TimeoffDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));

            var deleteRequest = new DeleteEntitiesCommand<DataLayer.Timeoff>(DbContext, queryResult.Result);
            var deleteResult = await deleteRequest.ExecuteAsync();

            if (deleteResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(TimeoffResource.TimeoffDeletionError)
                };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }

            return ResponseEntity(Mapper.Map<TimeoffDetailsDto>(deleteResult.Result));
        }

        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> ApproveTimeoffAsync(Guid id, TimeoffApproveDto approveDetails)
        {
            var queryRequest = new GetTimeoffForApprovalQuery(DbContext, id);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }

            if (queryResult.Result == null)
                return ResponseUnprocessableEntity<TimeoffDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));

            if (queryResult.Result.Status != ApprovalStatus.WaitingForApproval)
                return ResponseUnprocessableEntity<TimeoffDetailsDto>(
                    Resource.GetString(TimeoffResource.TimeoffApprovalError, queryResult.Result.Status));

            queryResult.Result.ApprovalSequenceNumber = approveDetails.ApproverSequenceNumber + 1;
            queryResult.Result.Status = new [] { ApproverType.Bypass, ApproverType.Final }.Contains(approveDetails.ApproverType)
                ? ApprovalStatus.Approved : ApprovalStatus.WaitingForApproval;

            var updateRequest = new UpdateEntitiesCommand<DataLayer.Timeoff>(DbContext, queryResult.Result);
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
                Status = (approveDetails.ApproverType == ApproverType.Bypass) ? ApprovalStatus.ApprovedBypass : ApprovalStatus.Approved,
                ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            };

            var response = await _approvalHistoryService.CreateEntityAsync(history);
            if (!response.IsSuccessful)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(TimeoffResource.TimeoffApprovalHistoryCreationError)
                };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }

            return await GetEntityAsync(id);
        }

        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> RejectTimeoffAsync(Guid id, TimeoffRejectDto rejectDetails)
        {
            var queryRequest = new GetTimeoffForApprovalQuery(DbContext, id);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }
            if (queryResult.Result == null)
                return ResponseEntity(Mapper.Map<TimeoffDetailsDto>(queryResult.Result));

            if (queryResult.Result.Status != ApprovalStatus.WaitingForApproval)
                return ResponseUnprocessableEntity<TimeoffDetailsDto>(
                    Resource.GetString(TimeoffResource.TimeoffRejectError, queryResult.Result.Status));

            queryResult.Result.Status = ApprovalStatus.Rejected;

            var updateRequest = new UpdateEntitiesCommand<DataLayer.Timeoff>(DbContext, queryResult.Result);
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

            var response = await _approvalHistoryService.CreateEntityAsync(history);
            if (!response.IsSuccessful)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(TimeoffResource.TimeoffApprovalHistoryCreationError)
                };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }

            return await GetEntityAsync(id);
        }

        public async Task<ServiceCollectionResponse<TimeoffApprovalQueueDto>> GetApprovalQueueSummaryAsync(
            DbRequest<TimeoffsCriteria> request,
            ApprovalPathSummaryListDto payload)
        {
            var query = new GetTimeoffsForApprovalQuery(DbContext, request, payload);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<TimeoffApprovalQueueDto>(error);
            }

            return ResponseCollection(Mapper.Map<List<TimeoffApprovalQueueDto>>(response.Result), response.TotalCount);
        }

        public async Task<ServiceCollectionResponse<TimeoffApprovalQueueDto>> GetApprovalQueueAsync(
            DbRequest<TimeoffsCriteria> request,
            ApprovalPathSummaryListDto payload)
        {
            var query = new GetTimeoffsForPathApprovalQuery(DbContext, request, payload);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<TimeoffApprovalQueueDto>(error);
            }

            return ResponseCollection(Mapper.Map<List<TimeoffApprovalQueueDto>>(response.Result), response.TotalCount);
        }

        public async Task<ServiceEntityResponse<TimeoffStatisticsDto>> GetApprovalStatisticsAsync(
            Guid approverId, 
            DbRequest<TimeoffsCriteria> request, 
            ApprovalPathSummaryListDto pathSummaryList)
        {
            var query = new GetTimeoffApprovalStatisticsQuery(DbContext, approverId, request, pathSummaryList);
            var result = await query.PerformQueryAsync();

            var myPending = await GetApprovalQueueSummaryAsync(request, pathSummaryList);
            result.Pendings = myPending.TotalCount;

            pathSummaryList.Status = ApprovalStatus.WaitingForApproval;
            var allPending = await GetApprovalQueueAsync(request, pathSummaryList);
            result.PendingOthers = allPending.Data
                .Count(allPendingTimeoff =>
                !myPending.Data.Any(myPendingTimeoff => myPendingTimeoff.Id == allPendingTimeoff.Id));

            return ResponseEntity(result);
        }

        public async Task<ServiceCollectionResponse<TimeoffReportResponseDto>> GetTimeoffReportsAsync(
            DbRequest<TimeoffsCriteria> request)
        {
            request.Criteria.IncludeHistory = true;

            var queryRequest = new GetTimeoffsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();

            if (queryResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<TimeoffReportResponseDto>(error);
            }

            return ResponseCollection(Mapper.Map<List<TimeoffReportResponseDto>>(queryResult.Result), queryResult.TotalCount);
        }

        private DataLayer.Timeoff PreProcessPayload(DataLayer.Timeoff timeoff)
        {
            timeoff.Status = ApprovalStatus.WaitingForApproval;
            timeoff.ApprovalSequenceNumber = 1;

            return timeoff;
        }

        private async Task<bool> CheckTimeoffDateOverlap(Guid id, Instant dateFrom, Instant dateTo)
        {
            var request = new DbRequest<TimeoffsCriteria>()
            {
                Criteria = new TimeoffsCriteria()
                {
                    NotId = id,
                    UserId = UserContext.GetInstance().UserId,
                    MinimumDate = dateFrom,
                    MaximumDate = dateTo
                }
            };
            var queryRequest = new GetTimeoffQuery(DbContext, request);
            var queryResponse = await queryRequest.ExecuteQueryAsync();
            if (queryResponse.Failed)
                throw new Exception(CoreResource.DatabaseIssue);

            var isOverlap = !queryResponse.Failed && queryResponse.Result != null;
            return isOverlap;
        }
    }
}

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
using NodaTime;

namespace Coengineer.Portal.Timesheet.Domain
{
    public class TimeoffService
        : EntityServiceBase<TimesheetDbContext,
            Timeoff,
            TimeoffDto,
            TimeoffDetailsDto,
            TimeoffCreateDto,
            TimeoffUpdateDto,
            TimeoffsCriteria>, ITimeoffService
    {
        private readonly ITimeoffApprovalHistoryService _approvalHistoryService;

        public TimeoffService(
            TimesheetDbContext context,
            IMapper mapper,
            ITimeoffApprovalHistoryService approvalHistoryService)
                : base(context, mapper)
        {
            _approvalHistoryService = approvalHistoryService;
        }

        public override async Task<ServiceEntityResponse<TimeoffDetailsDto>> GetEntityAsync(Guid id)
        {
            var request = new DbRequest<TimeoffsCriteria>(new TimeoffsCriteria()
            {
                Id = id,
                IncludeHistory = true,
                SortHistory = true
            });
            var queryRequest = new GetTimeoffsQuery(DbContext, request);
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

            return ResponseEntity(Mapper.Map<TimeoffDetailsDto>(queryResult.Result.FirstOrDefault()));
        }

        public override async Task<ServiceCollectionResponse<TimeoffDto>> GetEntitiesAsync(
            DbRequest<TimeoffsCriteria> request)
        {
            request.Criteria.IncludeHistory = true;
            request.Criteria.SortTimeoff = true;
            request.Criteria.SortHistory = true;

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

            var payload = PreProcessPayload(Mapper.Map<Timeoff>(createEntity));
            var createRequest = new CreateEntitiesCommand<Timeoff>(DbContext, payload);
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

            var request = new DbRequest<TimeoffsCriteria>(new TimeoffsCriteria() { Id = id });
            var queryRequest = new GetTimeoffsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }

            if (queryResult.Result.IsNullOrEmpty())
                return ResponseUnprocessableEntity<TimeoffDetailsDto>(Resource.GetString(CoreResource.EntityNotFound, id));

            var timeoff = queryResult.Result.FirstOrDefault();
            Mapper.Map(updateEntity, timeoff);
            timeoff = PreProcessPayload(timeoff);
            var updateRequest = new UpdateEntitiesCommand<Timeoff>(DbContext, timeoff);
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
                TimeoffId = timeoff.Id,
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
            var request = new DbRequest<TimeoffsCriteria>(new TimeoffsCriteria() { Id = id });
            var queryRequest = new GetTimeoffsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }

            if (queryResult.Result.IsNullOrEmpty())
                return ResponseUnprocessableEntity<TimeoffDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));

            var timeoff = queryResult.Result.FirstOrDefault();
            timeoff.Status = ApprovalStatus.Cancelled;

            var updateRequest = new UpdateEntitiesCommand<Timeoff>(DbContext, timeoff);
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
                TimeoffId = timeoff.Id,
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
            var request = new DbRequest<TimeoffsCriteria>(new TimeoffsCriteria() { Id = id });
            var queryRequest = new GetTimeoffsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }

            if (queryResult.Result.IsNullOrEmpty())
                return ResponseUnprocessableEntity<TimeoffDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));

            var timeoff = queryResult.Result.FirstOrDefault();
            var deleteRequest = new DeleteEntitiesCommand<Timeoff>(DbContext, timeoff);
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
            var request = new DbRequest<TimeoffsCriteria>(new TimeoffsCriteria()
            {
                Id = id,
                Statuses = new List<ApprovalStatus>() { ApprovalStatus.WaitingForApproval }
            });
            var query = new GetTimeoffsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }
            if (response.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<TimeoffDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            var timeoff = response.Result.FirstOrDefault();
            if (timeoff.Status != ApprovalStatus.WaitingForApproval)
                return ResponseUnprocessableEntity<TimeoffDetailsDto>(
                    Resource.GetString(TimeoffResource.TimeoffApprovalError, timeoff.Status));

            timeoff.ApprovalSequenceNumber += 1;
            timeoff.Status = approveDetails.ApproverType == ApproverType.Final
                ? ApprovalStatus.Approved : ApprovalStatus.WaitingForApproval;

            var updateRequest = new UpdateEntitiesCommand<Timeoff>(DbContext, timeoff);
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

            var historyResponse = await _approvalHistoryService.CreateEntityAsync(history);
            if (!historyResponse.IsSuccessful)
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
            var request = new DbRequest<TimeoffsCriteria>(new TimeoffsCriteria()
            {
                Id = id,
                Statuses = new List<ApprovalStatus>() { ApprovalStatus.WaitingForApproval }
            });
            var query = new GetTimeoffsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<TimeoffDetailsDto>(error);
            }
            if (response.Result.IsNullOrEmpty())
                return ResponseEntity(Mapper.Map<TimeoffDetailsDto>(response.Result));

            var timeoff = response.Result.FirstOrDefault();
            if (timeoff.Status != ApprovalStatus.WaitingForApproval)
                return ResponseUnprocessableEntity<TimeoffDetailsDto>(
                    Resource.GetString(TimeoffResource.TimeoffRejectError, timeoff.Status));

            timeoff.Status = ApprovalStatus.Rejected;

            var updateRequest = new UpdateEntitiesCommand<Timeoff>(DbContext, timeoff);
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

            var historyResponse = await _approvalHistoryService.CreateEntityAsync(history);
            if (!historyResponse.IsSuccessful)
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
            var query = new GetTimeoffsQuery(DbContext, request, payload);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<TimeoffApprovalQueueDto>(error);
            }

            var timeoffs = response.Result;
            if (timeoffs.IsNullOrEmpty())
                return ResponseEmptyCollection<TimeoffApprovalQueueDto>();

            var queues = UpdateTimesheetApprovalInfo<TimeoffApprovalQueueDto, TimeoffApprovalHistoryDto>(timeoffs, payload);
            return ResponseCollection(queues.ToList(), response.TotalCount);
        }

        public async Task<ServiceCollectionResponse<TimeoffApprovalQueueDto>> GetApprovalQueueAsync(
            DbRequest<TimeoffsCriteria> request,
            ApprovalPathSummaryListDto payload)
        {
            request.Criteria.UserIds = payload.ApprovalPathSummaries.SelectMany(summary => summary.UserIds);
            request.Criteria.IncludeHistory = true;
            request.Criteria.SortHistory = true;
            if (payload.Status.HasValue)
                request.Criteria.Statuses = new List<ApprovalStatus>() { payload.Status.Value };

            var query = new GetTimeoffsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<TimeoffApprovalQueueDto>(error);
            }

            var timeoffs = response.Result;
            if (timeoffs.IsNullOrEmpty())
                return ResponseEmptyCollection<TimeoffApprovalQueueDto>();

            var queues = UpdateTimesheetApprovalInfo<TimeoffApprovalQueueDto, TimeoffApprovalHistoryDto>(timeoffs, payload);
            return ResponseCollection(queues.ToList(), response.TotalCount);
        }

        public async Task<ServiceEntityResponse<TimeoffStatisticsDto>> GetApprovalStatisticsAsync(
            Guid approverId, 
            ApprovalPathSummaryListDto pathSummaryList)
        {
            var request = new DbRequest<TimeoffsCriteria>(new TimeoffsCriteria()
            {
                ApproverId = approverId,
                IncludeHistory = true
            });
            var query = new GetTimeoffsQuery(DbContext, request);
            var result = await query.ExecuteQueryAsync();
            if (result.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = result.ErrorMessage
                };
                return ResponseEntityError<TimeoffStatisticsDto>(error);
            }

            var statistics = new TimeoffStatisticsDto();

            statistics.Approvals = result.Result
                .Count(timeoff => timeoff.TimeoffApprovalHistories
                    .Any(history => history.Status == ApprovalStatus.Approved));

            statistics.Rejections = result.Result
                .Count(timesheet => timesheet.TimeoffApprovalHistories
                    .Any(history => history.Status == ApprovalStatus.Rejected));

            request.Criteria = new TimeoffsCriteria();
            pathSummaryList.Status = ApprovalStatus.WaitingForApproval;
            var myPending = await GetApprovalQueueSummaryAsync(request, pathSummaryList);
            statistics.Pendings = myPending.TotalCount;

            var allPending = await GetApprovalQueueAsync(request, pathSummaryList);
            statistics.PendingOthers = allPending.Data
                .Count(allPendingTimeoff => 
                !myPending.Data.Any(myPendingTimeoff => myPendingTimeoff.Id == allPendingTimeoff.Id));

            return ResponseEntity(statistics);
        }

        public async Task<ServiceCollectionResponse<TimeoffReportResponseDto>> GetTimeoffReportsAsync(
            DbRequest<TimeoffsCriteria> request)
        {
            request.Criteria.IncludeHistory = true;
            request.Criteria.SortTimeoff = true;
            request.Criteria.SortHistory = true;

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

        private Timeoff PreProcessPayload(Timeoff timeoff)
        {
            timeoff.Status = ApprovalStatus.WaitingForApproval;
            timeoff.ApprovalSequenceNumber = 1;

            return timeoff;
        }

        private async Task<bool> CheckTimeoffDateOverlap(Guid id, Instant dateFrom, Instant dateTo)
        {
            var request = new DbRequest<TimeoffsCriteria>(new TimeoffsCriteria()
            {
                NotId = id,
                UserId = UserContext.GetInstance().UserId,
                MinimumDate = dateFrom,
                MaximumDate = dateTo,
                Statuses = new List<ApprovalStatus>()
                {
                    ApprovalStatus.Submitted,
                    ApprovalStatus.WaitingForApproval,
                    ApprovalStatus.Approved
                }
            });
            var queryRequest = new GetTimeoffsQuery(DbContext, request);
            var queryResponse = await queryRequest.ExecuteQueryAsync();
            if (queryResponse.Failed)
                throw new Exception(CoreResource.DatabaseIssue);

            var isOverlap = !queryResponse.Failed && !queryResponse.Result.IsNullOrEmpty();
            return isOverlap;
        }

        private IEnumerable<TEntity> UpdateTimesheetApprovalInfo<TEntity, HistoryDto>(
            IEnumerable<Timeoff> timeoffs,
            ApprovalPathSummaryListDto approvalPathSummaries)
                where TEntity : TimeoffDto, IApprovalDto, new()
                where HistoryDto : TimeoffApprovalHistoryDto, IHistoryDto
        {
            var entityList = new List<TEntity>();

            foreach (var timeoff in timeoffs)
            {
                var timeoffEntity = Mapper.Map<TEntity>(timeoff);

                timeoffEntity.PendingApprover = approvalPathSummaries.ApprovalPathSummaries
                    .FirstOrDefault(pathSummary =>
                        pathSummary.UserIds
                            .Contains(timeoff.UserId)).ApprovalOrderNumber == timeoff.ApprovalSequenceNumber ?
                                PendingApproverType.Mine : PendingApproverType.Unknown;

                var nextApprover = ApprovalUtility.GetNextApprover(
                    timeoff.ApprovalSequenceNumber,
                    timeoff.UserId,
                    approvalPathSummaries.ApprovalPathSummaries);
                if (nextApprover != null)
                {
                    timeoffEntity.NextApproverId = nextApprover.Id;
                    timeoffEntity.NextApprover = nextApprover.Name;
                }

                var historyDtos = Mapper.Map<IEnumerable<HistoryDto>>(timeoff.TimeoffApprovalHistories);
                var processedBy = ApprovalUtility.GetLastProcessor(
                    historyDtos,
                    timeoff.UserId,
                    approvalPathSummaries.ApprovalPathSummaries);
                if (processedBy != null)
                {
                    timeoffEntity.ProcessedById = processedBy.Id;
                    timeoffEntity.ProcessedBy = processedBy.Name;
                }

                entityList.Add(timeoffEntity);
            }

            return entityList;
        }
    }
}

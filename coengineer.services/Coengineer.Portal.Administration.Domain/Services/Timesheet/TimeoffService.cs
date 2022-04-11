using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Administration.DataLayer;
using NodaTime;

namespace Coengineer.Portal.Administration.Domain
{
    public class TimeoffService : EntityServiceBase<AdministrationDbContext>, ITimeoffService
    {
        private readonly IEventBus _eventBus;

        public TimeoffService(
            AdministrationDbContext context,
            IUserContext userContext,
            IMapper mapper,

            IEventBus eventBus)
            : base(context, userContext, mapper)
        {
            _eventBus = eventBus;
        }

        public async Task<Response<List<TimeoffDto>>> SearchTimeoffsAsync(
            Request<TimeoffsCriteria> request)
        {
            var queryRequest = new GetTimeoffsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();

            if (queryResult.Failed)
            {
                var error = new Error() {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<List<TimeoffDto>>.BadRequestError(error);
            }

            var mappedEntities = Mapper.Map<List<TimeoffDto>>(queryResult.Data);
            return Response<List<TimeoffDto>>.Success(mappedEntities, queryResult.TotalCount);
        }

        public async Task<Response<List<TimeoffReportResponseDto>>> SearchTimeoffReportsAsync(
            Request<TimeoffReportCriteria> request)
        {
            var queryRequest = new GetTimeoffReportsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();

            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<List<TimeoffReportResponseDto>>.BadRequestError(error);
            }

            var timeoffReports = new List<TimeoffReportResponseDto>();
            foreach (var timeoffRange in queryResult.Data)
            {
                var timeoffs = Mapper.Map<List<TimeoffReportResponseDto>>(timeoffRange.Timeoffs);
                timeoffs.ForEach(timeoff => timeoff.UserId = timeoffRange.UserId);
                timeoffReports.AddRange(timeoffs);
            }

            return Response<List<TimeoffReportResponseDto>>.Success(timeoffReports, timeoffReports.Count);
        }

        public async Task<Response<TimeoffRangeDto>> GetTimeoffRangeAsync(Guid id)
        {
            var request = new Request<TimeoffRangesCriteria>(new TimeoffRangesCriteria() { Id = id });
            var queryRequest = new GetTimeoffRangesQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<TimeoffRangeDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<TimeoffRangeDto>(queryResult.Data.FirstOrDefault());
            return Response<TimeoffRangeDto>.Success(mappedEntity);
        }

        public async Task<Response<List<TimeoffRangeDto>>> SearchTimeoffRangesAsync(Request<TimeoffRangesCriteria> request)
        {
            var queryRequest = new GetTimeoffRangesQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();

            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<List<TimeoffRangeDto>>.BadRequestError(error);
            }

            var mappedEntities = Mapper.Map<List<TimeoffRangeDto>>(queryResult.Data);
            return Response<List<TimeoffRangeDto>>.Success(mappedEntities, queryResult.TotalCount);
        }

        public async Task<Response<TimeoffRangeDto>> UpdateTimeoffRangeAsync(Guid id, TimeoffRangeUpdateDto payload)
        {
            var request = new Request<TimeoffRangesCriteria>(new TimeoffRangesCriteria() { Id = id });
            var queryRequest = new GetTimeoffRangesQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<TimeoffRangeDto>.BadRequestError(error);
            }

            var targetTimeoffs = new List<Timeoff>();
            var entity = queryResult.Data.FirstOrDefault();
            entity.Timeoffs.ToList().ForEach(timeoff => Mapper.Map(payload, timeoff));

            var timeoffRange = Mapper.Map<TimeoffRange>(entity);
            var updateCommand = new UpdateEntitiesCommand<TimeoffRange>(
                DbContext, timeoffRange);
            var updateResponse = await updateCommand.ExecuteAsync();
            if (updateResponse.Failed || updateResponse.Data == null)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = updateResponse.ErrorMessage
                };
                return Response<TimeoffRangeDto>.BadRequestError(error);
            }

            var updatedTimeoffRange = Mapper.Map<TimeoffRangeDto>(updateResponse.Data.FirstOrDefault());

            // Dispatch the creation of approval history
            var eventPayload = new ExecuteApprovalActionEvent()
            {
                ExecutorUserId = UserContext.UserId,
                Requests = new List<ApprovalActionRequestDto>()
                {
                    ApprovalActionRequestDto.CreateSubmitRequest(
                        updatedTimeoffRange.UserId,
                        updatedTimeoffRange.Id,
                        EntityType.Timeoff)
                },
                JobDataSummary = new JobSummaryDto()
                {
                    JobId = Guid.NewGuid(),
                    JobType = JobType.Approval,
                    ReferenceObject = payload.ReferenceObject
                }
            };
            _eventBus.Publish(eventPayload);

            // Assign the updated timeoff job summary
            updatedTimeoffRange.JobSummary = eventPayload.JobDataSummary;
            updatedTimeoffRange.ApprovalStatus = ApprovalStatus.WaitingForApproval;

            return Response<TimeoffRangeDto>.Success(updatedTimeoffRange);
        }

        public async Task<Response<TimeoffRangeDto>> CreateTimeoffRangeAsync(TimeoffRangeCreateDto payload)
        {
            var entity = Mapper.Map<TimeoffRange>(payload);
            var timeoffs = new List<Timeoff>();

            var betweenDates = NodatimeUtility.GetDatesInBetween(entity.StartDate, entity.EndDate);
            foreach (var date in betweenDates)
            {
                var timeoff = Mapper.Map<Timeoff>(payload);
                timeoff.DateEntry = date;
                timeoffs.Add(timeoff);
            }

            entity.Timeoffs = timeoffs;
            var createCommand = new CreateEntitiesCommand<TimeoffRange>(DbContext, entity);
            var createResponse = await createCommand.ExecuteAsync();
            if (createResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = createResponse.ErrorMessage
                };
                return Response<TimeoffRangeDto>.BadRequestError(error);
            }

            var createdEntity = Mapper.Map<TimeoffRangeDto>(createResponse.Data.FirstOrDefault());

            // Dispatch the creation of approval history
            var eventPayload = new ExecuteApprovalActionEvent()
            {
                ExecutorUserId = UserContext.UserId,
                Requests = ApprovalActionRequestDto.CreateDraftAndSubmitRequest(
                        createdEntity.UserId,
                        createdEntity.Id,
                        EntityType.Timeoff),
                JobDataSummary = new JobSummaryDto()
                {
                    JobId = Guid.NewGuid(),
                    JobType = JobType.Approval,
                    ReferenceObject = payload.ReferenceObject
                }
            };
            _eventBus.Publish(eventPayload);

            // Construct response payload based on the job summary information
            createdEntity.JobSummary = eventPayload.JobDataSummary;
            createdEntity.ApprovalStatus = ApprovalStatus.WaitingForApproval;

            return Response<TimeoffRangeDto>.Success(createdEntity);
        }

        private async Task<bool> ValidateOverlappingDates(Instant dateFrom, Instant dateTo, IEnumerable<Guid> IdsToAvoid)
        {
            var request = new Request<TimeoffRangesCriteria>(new TimeoffRangesCriteria()
            {
                UserId = UserContext.UserId,
                StartDate = dateFrom,
                EndDate = dateTo,
                Ids = IdsToAvoid
            });
            var queryRequest = new GetTimeoffRangesQuery(DbContext, request);
            var queryResponse = await queryRequest.ExecuteQueryAsync();
            if (queryResponse.Failed)
                throw new Exception(CoreResource.DatabaseIssue);

            var isOverlap = !queryResponse.Failed && !queryResponse.Data.IsNullOrEmpty();
            return isOverlap;
        }
    }
}

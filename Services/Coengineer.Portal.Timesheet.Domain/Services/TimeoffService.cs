using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.JobCore;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Timesheet.DataLayer;
using NodaTime;

namespace Coengineer.Portal.Timesheet.Domain
{
    public class TimeoffService
        : EntityServiceBase<TimesheetDbContext>, ITimeoffService
    {
        private readonly IEventBus _eventBus;

        public TimeoffService(
            TimesheetDbContext context,
            IEventBus eventBus,
            IMapper mapper)
                : base(context, mapper)
        {
            _eventBus = eventBus;
        }

        public async Task<Response<List<TimeoffDto>>> SearchTimeoffsAsync(
            Request<TimeoffsCriteria> request)
        {
            request.Criteria.SortTimeoff = true;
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
            Request<TimeoffsCriteria> request)
        {
            request.Criteria.SortTimeoff = true;
            var queryRequest = new GetTimeoffsQuery(DbContext, request);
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

            var timeoffReport = Mapper.Map<List<TimeoffReportResponseDto>>(queryResult.Data);
            return Response<List<TimeoffReportResponseDto>>.Success(timeoffReport, queryResult.TotalCount);
        }

        public async Task<Response<TimeoffDto>> GetTimeOffAsync(Guid id)
        {
            var request = new Request<TimeoffsCriteria>(new TimeoffsCriteria() { Id = id });
            var queryRequest = new GetTimeoffsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<TimeoffDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<TimeoffDto>(queryResult.Data.FirstOrDefault());
            return Response<TimeoffDto>.Success(mappedEntity);
        }

        public async Task<Response<TimeoffRangeDto>> CreateTimeoffAsync(TimeoffCreateDetailsDto createEntity)
        {
            // Validates the overllapping dates first before creating the actual result
            var isDateOverlap = await ValidateOverlappingDates(
                createEntity.DateFrom,
                createEntity.DateTo,
                createEntity.Ids);
            if (isDateOverlap)
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.UnprocessableEntityError)
                };
                return Response<TimeoffRangeDto>.UnprocessableEntityError(error);
            }
            var payloads = new List<Timeoff>();
            var betweenDates = NodatimeUtility.GetDatesInBetween(createEntity.DateFrom, createEntity.DateTo);
            foreach (var date in betweenDates)
            {
                var payload = Mapper.Map<Timeoff>(createEntity);
                payload.DateEntry = date;
                payloads.Add(payload);
            }
            var createRequest = new CreateEntitiesCommand<Timeoff>(DbContext, payloads.ToArray());
            var createResult = await createRequest.ExecuteAsync();
            if (createResult.Failed)
            {
                var error = new Error() {
                    Code = ErrorCode.DatabaseError,
                    Message = createResult.ErrorMessage
                };
                return Response<TimeoffRangeDto>.BadRequestError(error);
            }

            // Create the associated job for the Submit
            var jobProcess = JobFactoryManager
                .InitializeFactories(_eventBus)
                .GetJobFactory(JobType.Approval);
            var job = jobProcess.GetJobInfo();
            var actionRequests = new List<ApprovalActionRequestDto>();

            foreach (var createdTimeoff in createResult.Data.ToList())
            {
                jobProcess
                    .GenerateTaskProcessor()
                    .SetResourceId(createdTimeoff.Id)
                    .SetDescription(Resource.GetString(CoreResource.CreateTimeoff))
                    .SetInformation(Resource.GetString(CoreResource.SuccessfullySaved))
                    .SetStatus(JobStatus.Completed);

                actionRequests.AddRange(ApprovalActionRequestDto.CreateDraftAndSubmitRequest(
                    createdTimeoff.UserId,
                    createdTimeoff.Id,
                    ModuleCode.Timeoff));
            }

            // Dispatch the creation of approval history
            var eventPayload = new ExecuteApprovalActionEvent()
            {
                Requests = actionRequests,
                JobDataSummary = new JobSummaryDto()
                {
                    Id = job.Id.Value,
                    Type = JobType.Approval,
                    ReferenceObject = createEntity.ReferenceObject
                }
            };
            _eventBus.Publish(eventPayload);

            // Construct response payload based on the job summary information
            var timeoffRange = new TimeoffRangeDto()
            {
                Timeoffs = Mapper.Map<List<TimeoffDto>>(createResult.Data),
                JobSummary = eventPayload.JobDataSummary
            };
            return Response<TimeoffRangeDto>.Success(timeoffRange);
        }

        public async Task<Response<TimeoffDto>> UpdateTimeOffAsync(Guid id, TimeoffUpdateDto updateEntity)
        {
            // Update the associated timeoff
            var updatedEntity = await UpdateEntityAsync<Timeoff, TimeoffUpdateDto, TimeoffsCriteria, TimeoffDto>(id, updateEntity);
            if (updatedEntity.Failed || updatedEntity.Data == null)
            {
                return updatedEntity;
            }

            // Create the associated job for the Submit
            var jobProcess = JobFactoryManager
                .InitializeFactories(_eventBus)
                .GetJobFactory(JobType.Approval);
            var job = jobProcess.GetJobInfo();

            // Dispatch the creation of approval history
            var eventPayload = new ExecuteApprovalActionEvent()
            {
                Requests = new List<ApprovalActionRequestDto>()
                {
                    ApprovalActionRequestDto.CreateSubmitRequest(
                        updatedEntity.Data.UserId,
                        updatedEntity.Data.Id,
                        ModuleCode.Timeoff)
                },
                JobDataSummary = new JobSummaryDto()
                {
                    Id = job.Id.Value,
                    Type = JobType.Approval,
                    ReferenceObject = updateEntity.ReferenceObject
                }
            };
            _eventBus.Publish(eventPayload);

            // Assign the updated timeoff job summary
            updatedEntity.Data.JobSummary = eventPayload.JobDataSummary;
            return updatedEntity;
        }

        private async Task<bool> ValidateOverlappingDates(Instant dateFrom, Instant dateTo, IEnumerable<Guid> IdsToAvoid)
        {
            var request = new Request<TimeoffsCriteria>(new TimeoffsCriteria()
            {
                UserId = UserContext.GetInstance().UserId,
                MinimumDate = dateFrom,
                MaximumDate = dateTo,
                Ids = IdsToAvoid
            });
            var queryRequest = new GetTimeoffsQuery(DbContext, request);
            var queryResponse = await queryRequest.ExecuteQueryAsync();
            if (queryResponse.Failed)
                throw new Exception(CoreResource.DatabaseIssue);

            var isOverlap = !queryResponse.Failed && !queryResponse.Data.IsNullOrEmpty();
            return isOverlap;
        }
    }
}

using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.JobCore;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using NodaTime;

namespace Coengineer.Portal.Administration.Domain
{
    public class UpdateJobEventHandler : IIntegrationEventHandler<UpdateJobEvent>
    {
        private readonly AdministrationDbContext _context;
        private readonly ILogger<UpdateJobEventHandler> _logger;
        private readonly IMapper _mapper;
        private readonly IEventBusJob _eventBusJob;

        public UpdateJobEventHandler(
            AdministrationDbContext context,
            ILogger<UpdateJobEventHandler> logger,
            IMapper mapper,
            IEventBusJob eventBusJob)
        {
            _context = context;
            _logger = logger;
            _mapper = mapper;
            _eventBusJob = eventBusJob;
        }

        public async Task Handle(UpdateJobEvent @event)
        {
            if (!ValidateAuthentication()) { return; }
            Job jobDetails = null;
            var jobAlreadyExist = false;

            if (@event.Job.Id.HasValue)
            {
                var queryRequest = new DbRequest<JobsCriteria>(new JobsCriteria() { Id = (Guid)@event.Job.Id });
                var queryPayload = new GetEntitiesQuery<Job, JobsCriteria>(_context, queryRequest);
                var queryResult = await queryPayload.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    _logger.LogError(queryResult.ErrorMessage);
                    return;
                }
                if (queryResult.Result.IsNullOrEmpty())
                {
                    _logger.LogError(Resource.GetString(CoreResource.EntityNotFound, queryRequest.Criteria.Id));
                    return;
                }

                jobAlreadyExist = !Equals(queryResult.Result, null);
                jobDetails = queryResult.Result.FirstOrDefault() ?? new Job();
                jobDetails.Id = (Guid)@event.Job.Id;
            }
            var mappedEntity = _mapper.Map(@event.Job, jobDetails);

            if (jobAlreadyExist)
            {
                var updateCommand = new UpdateEntitiesCommand<Job>(_context, mappedEntity);
                var updateResult = await updateCommand.ExecuteAsync();
                if (updateResult.Failed)
                {
                    _logger.LogError(updateResult.ErrorMessage);
                    return;
                }
                NotifyJobChange(updateResult.Result?.ToList()?.FirstOrDefault());
            }
            else
            {
                mappedEntity.StartDate = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow);
                var createCommand = new CreateEntitiesCommand<Job>(_context, mappedEntity);
                var createResult = await createCommand.ExecuteAsync();
                if (createResult.Failed)
                {
                    _logger.LogError(createResult.ErrorMessage);
                    return;
                }
                NotifyJobChange(createResult.Result?.ToList()?.FirstOrDefault());
            }
        }

        private void NotifyJobChange(Job job)
        {
            if (job == null) { return; }
            var jobDto = _mapper.Map<JobDto>(job);

            var userContext = UserContext.GetInstance();
            var routingKey = JobUtility.GenerateRoutingKey(
                ApiConstants.JobPrefix,
                userContext.CompanyId?.ToString(),
                ApiConstants.JobSalt);

            _eventBusJob.Publish(routingKey, jobDto);
        }

        private bool ValidateAuthentication()
        {
            var userContext = UserContext.GetInstance();
            return userContext.UserId != Guid.Empty;
        }
    }
}

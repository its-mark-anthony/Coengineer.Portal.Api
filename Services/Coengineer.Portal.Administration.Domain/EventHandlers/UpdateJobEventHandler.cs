using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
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
        private readonly IEnvironmentSettingsBase _environmentSettings;

        public UpdateJobEventHandler(
            AdministrationDbContext context,
            IEnvironmentSettingsBase environmentSettings,
            ILogger<UpdateJobEventHandler> logger,
            IMapper mapper,
            IEventBusJob eventBusJob)
        {
            _context = context;
            _environmentSettings = environmentSettings;
            _logger = logger;
            _mapper = mapper;
            _eventBusJob = eventBusJob;
        }

        public async Task Handle(UpdateJobEvent @event)
        {
            Job jobDetails = null;
            var jobAlreadyExist = false;

            if (@event.Job.Id.HasValue)
            {
                var queryRequest = new Request<JobsCriteria>(new JobsCriteria() { Id = (Guid)@event.Job.Id });
                var queryPayload = new GetJobsQuery(_context, queryRequest);
                var queryResult = await queryPayload.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    _logger.LogError(queryResult.ErrorMessage);
                    return;
                }

                jobAlreadyExist = !queryResult.Data.IsNullOrEmpty();
                jobDetails = queryResult.Data.FirstOrDefault() ?? new Job();
                jobDetails.Id = (Guid)@event.Job.Id;

                // TODO(apascual): As of now we want to delete all associated
                // task for specific job, however, in the future we may want to consider
                // updating the task and notify the changes to client side, in that case
                // we want to iterate to update individual data for the task.
                if (!jobDetails.Tasks.IsNullOrEmpty())
                {
                    var existingTasks = new DeleteEntitiesCommand<JobTask>(
                        _context, jobDetails.Tasks.ToArray());
                    await existingTasks.ExecuteAsync();
                }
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
                NotifyJobChange(updateResult.Data?.ToList()?.FirstOrDefault());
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
                NotifyJobChange(createResult.Data?.ToList()?.FirstOrDefault());
            }
        }

        public async Task<bool> Validate(UpdateJobEvent @event)
        {
            var userContext = await UserContext.GetInstanceAsync();
            if (userContext.UserId == Guid.Empty)
            {
                return false;
            }

            // Validate against the event creation date if the record already exist to prevent duplication
            // TODO(apascual): We need to add eventid on the job to filter the jobs and prevent duplication
            var queryRequest = new Request<JobsCriteria>(new JobsCriteria()
            {
                StartDate = @event.CreationDate,
                EndDate = @event.CreationDate.Plus(Duration.FromSeconds(3))
            });
            var queryPayload = new GetJobsQuery(_context, queryRequest);
            var queryResult = await queryPayload.ExecuteQueryAsync();
            var valueFound = queryResult?.Data?.ToList();
            return !valueFound.Any();
        }

        private void NotifyJobChange(Job job)
        {
            if (job == null) { return; }
            var jobDto = _mapper.Map<JobDto>(job);

            var userContext = UserContext.GetInstance();
            var routingKey = JobUtility.GenerateRoutingKey(
                _environmentSettings.RabbitMqWebstompRoutePrefix,
                userContext.CompanyId?.ToString(),
                _environmentSettings.RabbitMqWebstompSalt);

            _eventBusJob.Publish(routingKey, jobDto);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Administration.Domain
{
    public class UpdateJobEventHandler : IIntegrationEventHandler<UpdateJobEvent>
    {
        private readonly AdministrationDbContext _context;
        private readonly ILogger<UpdateJobEventHandler> _logger;
        private readonly IMapper _mapper;
        private readonly IEventBusJob _eventBusJob;
        private readonly IEnvironmentSettingsBase _environmentSettings;
        private readonly IUserContextService _userContextService;

        public UpdateJobEventHandler(
            AdministrationDbContext context,
            IEnvironmentSettingsBase environmentSettings,
            ILogger<UpdateJobEventHandler> logger,
            IMapper mapper,
            IEventBusJob eventBusJob,
            IUserContextService userContextService)
        {
            _context = context;
            _environmentSettings = environmentSettings;
            _logger = logger;
            _mapper = mapper;
            _eventBusJob = eventBusJob;
            _userContextService = userContextService;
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
                mappedEntity.UpdatedOn = @event.CreationDate;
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
                mappedEntity.CreatedOn = @event.CreationDate;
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
            if (_userContextService.Identity.UserId != Guid.Empty)
            {
                return false;
            }

            // Validate against content of data to prevent duplication of job
            var hasJobData = @event.Job.CompanyId.HasValue &&
                @event.Job.CreatorId.HasValue &&
                @event.Job.StartDate.HasValue;
            if (!hasJobData) { return hasJobData; }

            //  Validate agains the existence of job in the database
            var jobCriteria = new JobsCriteria()
            {
                Id = @event.Job.Id,
                StartDate = @event.Job.StartDate,
                EndDate = @event.Job.EndDate,
                Statuses = new List<JobStatus>() { @event.Job.Status }
            };
            var jobQuery = new GetJobsQuery(_context, new Request<JobsCriteria>(jobCriteria));
            var jobResult = await jobQuery.ExecuteQueryAsync();
            var jobList = jobResult.Data?.ToList();
            return !jobList.Any();
        }

        private void NotifyJobChange(Job job)
        {
            if (job == null) { return; }
            var jobDto = _mapper.Map<JobDto>(job);

            var userIdentity = _userContextService.Identity;
            var routingKey = JobUtility.GenerateRoutingKey(
                _environmentSettings.RabbitMqWebstompRoutePrefix,
                userIdentity.CompanyId.ToString(),
                _environmentSettings.RabbitMqWebstompSalt);

            _eventBusJob.Publish(routingKey, jobDto);
        }
    }
}

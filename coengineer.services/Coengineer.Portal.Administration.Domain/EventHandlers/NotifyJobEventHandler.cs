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
    public class NotifyJobEventHandler :
        IntegrationEventHandlerBase,
        IIntegrationEventHandler<NotifyJobEvent>
    {
        private readonly AdministrationDbContext _context;
        private readonly ILogger<NotifyJobEventHandler> _logger;
        private readonly IMapper _mapper;
        private readonly IEventBusJob _eventBusJob;
        private readonly IEnvironmentSettingsBase _environmentSettings;
        private readonly IJobService _jobService;
        public NotifyJobEventHandler(
            IServiceProvider serviceProvider,

            AdministrationDbContext context,
            IEnvironmentSettingsBase environmentSettings,
            ILogger<NotifyJobEventHandler> logger,
            IMapper mapper,
            IEventBusJob eventBusJob,

            IJobService jobService)
            : base(serviceProvider)
        {
            _context = context;
            _environmentSettings = environmentSettings;
            _logger = logger;
            _mapper = mapper;
            _eventBusJob = eventBusJob;
            _jobService = jobService;
        }

        public async Task Handle(NotifyJobEvent @event)
        {
            var jobResult = await _jobService.SaveJobAsync(@event.Job.Id, @event.Job);
            NotifyJobChange(jobResult.Data);
        }

        public async Task<bool> Validate(NotifyJobEvent @event)
        {
            // Validate against content of data to prevent duplication of job
            var hasJobData = @event.Job.CompanyId.HasValue &&
                @event.Job.CreatorId.HasValue &&
                @event.Job.StartDate.HasValue;
            if (!hasJobData) { return hasJobData; }

            //  Validate agains the existence of job in the database
            var jobCriteria = new JobsCriteriaDto()
            {
                Id = @event.Job.Id,
                StartDate = @event.Job.StartDate,
                EndDate = @event.Job.EndDate,
                Statuses = new List<JobStatus>() { @event.Job.Status }
            };
            var jobList = await _jobService.GetJobsAsync(jobCriteria);
            return !jobList.Data.Any();
        }

        private void NotifyJobChange(JobDto job)
        {
            if (job == null) { return; }
            var routingKey = JobUtility.GenerateRoutingKey(
                _environmentSettings.RabbitMqWebstompRoutePrefix,
                job.CompanyId.ToString(),
                _environmentSettings.RabbitMqWebstompSalt);

            _eventBusJob.Publish(routingKey, job);
        }
    }
}

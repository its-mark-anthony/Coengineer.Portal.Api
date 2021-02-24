using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Administration.Domain
{
    public class UpdateJobEventHandler : IIntegrationEventHandler<UpdateJobEvent>
    {
        private readonly AdministrationDbContext _context;
        private readonly ILogger<UpdateJobEventHandler> _logger;
        private readonly IMapper _mapper;
        private readonly IEventBus _eventBus;

        public UpdateJobEventHandler(
            AdministrationDbContext context,
            ILogger<UpdateJobEventHandler> logger,
            IMapper mapper,
            IEventBus eventBus)
        {
            _context = context;
            _logger = logger;
            _mapper = mapper;
            _eventBus = eventBus;
        }

        public async Task Handle(UpdateJobEvent @event)
        {
            // TODO(apascual): Remove the return once the job has been implemented
            return;

            Job jobDetails = null;

            if (@event.Job.Id.HasValue)
            {
                var queryPayload = new GetEntityQuery<Job>(_context, (Guid)@event.Job.Id);
                var queryResult = await queryPayload.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    _logger.LogError(queryResult.ErrorMessage);
                    return;
                }
                NotifyJobChange(queryResult.Result);
                jobDetails = queryResult.Result;
            }

            var mappedEntity = _mapper.Map(@event.Job, jobDetails);

            if (@event.Job.Id.HasValue)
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

            // TODO(apascual):
            // 1. Think on how to dispatch the job queue
            // 2. Do we need to create a Job Event Dispatcher with different exchange?

            _eventBus.Publish(new NotifyJobChangeEvent()
            {
                Job = jobDto
            });
        }
    }
}

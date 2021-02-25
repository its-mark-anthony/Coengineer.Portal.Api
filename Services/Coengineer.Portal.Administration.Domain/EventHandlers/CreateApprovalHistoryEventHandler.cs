using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.JobCore;
using Coengineer.Portal.Models;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Administration.Domain
{
    public class CreateApprovalHistoryEventHandler : IIntegrationEventHandler<CreateApprovalHistoryEvent>
    {
        private readonly AdministrationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateApprovalHistoryEventHandler> _logger;
        private readonly IEventBus _eventBus;

        public CreateApprovalHistoryEventHandler(
            AdministrationDbContext context,
            ILogger<CreateApprovalHistoryEventHandler> logger,
            IMapper mapper,
            IEventBus eventBus)
        {
            _context = context;
            _logger = logger;
            _mapper = mapper;
            _eventBus = eventBus;
        }

        public async Task Handle(CreateApprovalHistoryEvent @event)
        {
            var jobProcess = JobFactoryManager<ApprovalHistoryCreateDto>
                .InitializeFactories(_eventBus)
                .GetJobFactory(@event.JobType, @event.JobId)
                .UpdateJobInfo(@event.ApprovalHistoryCreate.EntityId, @event.ApprovalHistoryCreate);

            jobProcess.NotifyJobStart();

            var entity = _mapper.Map<ApprovalHistory>(@event.ApprovalHistoryCreate);
            var command = new CreateEntitiesCommand<ApprovalHistory>(_context, entity);
            var response = await command.ExecuteAsync();
            if (response.Failed)
            {
                _logger.LogError(response.ErrorMessage);
                jobProcess.NotifyJobFailure();
                return;
            }

            jobProcess.NotifyJobCompletion();
        }
    }
}

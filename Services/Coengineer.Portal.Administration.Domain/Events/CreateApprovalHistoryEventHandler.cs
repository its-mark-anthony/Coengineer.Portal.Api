using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.EventBus;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Administration.Domain
{
    public class CreateApprovalHistoryEventHandler : IIntegrationEventHandler<CreateApprovalHistoryEvent>
    {
        private readonly AdministrationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateApprovalHistoryEventHandler> _logger;

        public CreateApprovalHistoryEventHandler(
            AdministrationDbContext context,
            ILogger<CreateApprovalHistoryEventHandler> logger,
            IMapper mapper)
        {
            _context = context;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task Handle(CreateApprovalHistoryEvent @event)
        {
            var entity = _mapper.Map<ApprovalHistory>(@event.ApprovalHistoryCreate);
            var command = new CreateEntitiesCommand<ApprovalHistory>(_context, entity);
            var response = await command.ExecuteAsync();
            if (response.Failed)
            {
                _logger.LogError(response.ErrorMessage);
                return;
            }
        }
    }
}

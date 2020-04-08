using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.EventBus;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Project.Service
{
    public class ProjectOrderCreateEventHandler : IIntegrationEventHandler<OrderCreateEvent>
    {
        private readonly ILogger<OrderCreateEventHandler> _logger;

        public ProjectOrderCreateEventHandler(ILogger<OrderCreateEventHandler> logger)
        {
            _logger = logger;
        }

        public async Task Handle(OrderCreateEvent @event)
        {
            await Task.Run(() =>
            {
                _logger.LogInformation("Project module Has been notified.");
            });
        }
    }
}

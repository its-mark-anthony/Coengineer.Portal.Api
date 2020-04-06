using System.Threading.Tasks;
using Coengineer.Portal.EventBus;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Core
{
    public class OrderCreateEventHandler : IIntegrationEventHandler<OrderCreateEvent>
    {
        private readonly ILogger<OrderCreateEventHandler> _logger;

        public OrderCreateEventHandler(ILogger<OrderCreateEventHandler> logger)
        {
            _logger = logger;
        }

        public async Task Handle(OrderCreateEvent @event)
        {
            await Task.Run(() =>
            {
                _logger.LogInformation("Default Order Create Event Handler has been dispatched!.");
                // TODO(apascual): Do something when some microservice needs to create a project :)
            });
        }
    }
}

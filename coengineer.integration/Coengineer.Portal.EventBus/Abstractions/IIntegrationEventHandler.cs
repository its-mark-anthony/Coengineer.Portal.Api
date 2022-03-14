using System.Threading.Tasks;

namespace Coengineer.Portal.EventBus
{
    public interface IIntegrationEventHandler<in TIntegrationEvent> : IIntegrationEventHandler
        where TIntegrationEvent : IntegrationEvent
    {
        Task Handle(TIntegrationEvent @event);
        Task<bool> Validate(TIntegrationEvent @event);
    }

    public interface IIntegrationEventHandler
    {
    }
}

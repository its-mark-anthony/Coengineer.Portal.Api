namespace Coengineer.Portal.EventBus
{
    public interface IEventBus
    {
        void Publish(IntegrationEvent @event);

        void PublishJob<TData>(string routingKey, TData data);

        void Subscribe<TEvent, TEventHandler>()
            where TEvent : IntegrationEvent
            where TEventHandler : IIntegrationEventHandler<TEvent>;

        void Unsubscribe<TEvent, TEventHandler>()
            where TEvent : IntegrationEvent
            where TEventHandler : IIntegrationEventHandler<TEvent>;
    }
}

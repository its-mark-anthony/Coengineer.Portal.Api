namespace Coengineer.Portal.EventBus
{
    public interface IEventBusJob
    {
        void Publish<TData>(string routingKey, TData data);
    }
}

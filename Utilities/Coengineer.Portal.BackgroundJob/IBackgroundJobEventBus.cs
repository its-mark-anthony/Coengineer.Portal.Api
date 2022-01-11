namespace Coengineer.Portal.BackgroundJob
{
    public interface IBackgroundJobEventBus
    {
        void Publish(BackgroundJobEvent @event);

        void Subscribe<TEvent, TEventHandler>()
            where TEvent : BackgroundJobEvent
            where TEventHandler : IBackgroundJobEventHandler<TEvent>;

        void Unsubscribe<TEvent, TEventHandler>()
            where TEvent : BackgroundJobEvent
            where TEventHandler : IBackgroundJobEventHandler<TEvent>;
    }
}

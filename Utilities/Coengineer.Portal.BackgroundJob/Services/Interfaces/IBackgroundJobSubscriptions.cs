using System;
using System.Collections.Generic;

namespace Coengineer.Portal.BackgroundJob
{
    public interface IBackgroundJobSubscriptions
    {
        //void Subscribe(IServiceCollection serviceCollection);
        //void Unsubscribe();

        bool IsEmpty { get; }

        event EventHandler<string> SubscriptionRemoved;

        public void AddSubscription<TEvent, TEventHandler>()
            where TEvent : BackgroundJobEvent
            where TEventHandler : IBackgroundJobEventHandler<TEvent>;

        public void RemoveSubscription<TEvent, TEventHandler>()
            where TEvent : BackgroundJobEvent
            where TEventHandler : IBackgroundJobEventHandler<TEvent>;

        public Type GetEventHandlerTypeFor(Type eventType);

        string GetEventKey<TEvent>()
            where TEvent : BackgroundJobEvent;

        public bool HasEventSubscriptionFor(string eventName);

        public ICollection<Type> GetEventHandlersFor(string eventName);

        public void ClearSubscriptions();
    }
}

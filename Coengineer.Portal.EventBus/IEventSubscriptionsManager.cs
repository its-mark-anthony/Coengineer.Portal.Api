using System;
using System.Collections.Generic;

namespace Coengineer.Portal.EventBus
{
    public interface IEventSubscriptionsManager
    {
        bool IsEmpty { get; }
        event EventHandler<string> SubscriptionRemoved;

        public void AddSubscription<TEvent, TEventHandler>()
            where TEvent : IntegrationEvent
            where TEventHandler : IIntegrationEventHandler<TEvent>;

        public void RemoveSubscription<TEvent, TEventHandler>()
            where TEvent : IntegrationEvent
            where TEventHandler : IIntegrationEventHandler<TEvent>;

        public void ClearSubscriptions();

        public bool HasEventSubscriptionFor<TEvent>()
            where TEvent : IntegrationEvent;

        public bool HasEventSubscriptionFor(string eventName);

        public IEnumerable<SubscriptionDetails> GetEventHandlersFor<TEvent>()
            where TEvent : IntegrationEvent;

        public IEnumerable<SubscriptionDetails> GetEventHandlersFor(string eventName);

        public Type GetEventTypeFor(string eventName);

        public string GetEventKey<TEvent>()
            where TEvent : IntegrationEvent;
    }
}

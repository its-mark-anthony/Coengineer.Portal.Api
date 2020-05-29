using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.EventBus
{
    public class EventSubscriptionsManager : IEventSubscriptionsManager
    {
        public event EventHandler<string> SubscriptionRemoved;

        private readonly List<Type> _eventTypes;
        private readonly Dictionary<string, List<SubscriptionDetails>> _eventHandlers;

        public EventSubscriptionsManager()
        {
            _eventTypes = new List<Type>();
            _eventHandlers = new Dictionary<string, List<SubscriptionDetails>>();
        }

        public bool IsEmpty => !_eventHandlers.Keys.Any();

        public void AddSubscription<TEvent, TEventHandler>()
            where TEvent : IntegrationEvent
            where TEventHandler : IIntegrationEventHandler<TEvent>
        {
            var eventName = GetEventKey<TEvent>();
            var eventHandlerType = typeof(TEventHandler);

            if (!HasEventSubscriptionFor<TEvent>())
            {
                _eventHandlers.Add(eventName, new List<SubscriptionDetails>());
            }

            _eventHandlers.TryGetValue(eventName, out var eventSubscriptions);

            if (eventSubscriptions.Any(item => item.HandlerType.Equals(eventHandlerType)))
            {
                throw new ArgumentException(
                    $"Handler Type {eventHandlerType.Name} already registered for '{eventName}'",
                    nameof(eventHandlerType));
            }
            eventSubscriptions.Add(new SubscriptionDetails(eventHandlerType));

            if (!_eventTypes.Contains(typeof(TEvent)))
            {
                _eventTypes.Add(typeof(TEvent));
            }
        }

        public void RemoveSubscription<TEvent, TEventHandler>()
            where TEvent : IntegrationEvent
            where TEventHandler : IIntegrationEventHandler<TEvent>
        {
            var eventName = GetEventKey<TEvent>();

            _eventHandlers.TryGetValue(eventName, out var eventSubscriptions);
            var subscriptionFound = eventSubscriptions.SingleOrDefault(item => item.HandlerType.Equals(typeof(TEventHandler)));
            if (Equals(subscriptionFound, null)) { return; }

            eventSubscriptions.Remove(subscriptionFound);
            if (!eventSubscriptions.Any())
            {
                _eventHandlers.Remove(eventName);
                RaiseEventRemoved(eventName);
            }
        }

        public void ClearSubscriptions()
        {
            _eventHandlers.Clear();
        }

        public IEnumerable<SubscriptionDetails> GetEventHandlersFor(string eventName)
        {
            _eventHandlers.TryGetValue(eventName, out var eventHandlers);
            return eventHandlers.AsEnumerable();
        }

        public IEnumerable<SubscriptionDetails> GetEventHandlersFor<TEvent>()
            where TEvent : IntegrationEvent
        {
            var eventKey = GetEventKey<TEvent>();
            return GetEventHandlersFor(eventKey);
        }

        public bool HasEventSubscriptionFor(string eventName)
        {
            return _eventHandlers.ContainsKey(eventName);
        }

        public bool HasEventSubscriptionFor<TEvent>()
            where TEvent : IntegrationEvent
        {
            var eventKey = GetEventKey<TEvent>();
            return _eventHandlers.ContainsKey(eventKey);
        }

        public Type GetEventTypeFor(string eventName)
        {
            return _eventTypes.SingleOrDefault(t => t.Name == eventName);
        }

        public string GetEventKey<TEvent>()
            where TEvent : IntegrationEvent
        {
            return typeof(TEvent).Name;
        }

        private void RaiseEventRemoved(string eventName)
        {
            var handler = SubscriptionRemoved;
            handler?.Invoke(this, eventName);
        }
    }
}

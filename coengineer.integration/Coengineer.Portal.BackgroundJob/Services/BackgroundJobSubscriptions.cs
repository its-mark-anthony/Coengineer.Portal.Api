using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.BackgroundJob
{
    public class BackgroundJobSubscriptions : IBackgroundJobSubscriptions
    {
        public event EventHandler<string> SubscriptionRemoved;

        private readonly List<Type> _eventTypes;
        private readonly Dictionary<string, List<Type>> _eventHandlerMap;

        public BackgroundJobSubscriptions()
        {
            _eventTypes = new List<Type>();
            _eventHandlerMap = new Dictionary<string, List<Type>>();
        }

        public bool IsEmpty => !_eventHandlerMap.Keys.Any();

        public void AddSubscription<TEvent, TEventHandler>()
            where TEvent : BackgroundJobEvent
            where TEventHandler : IBackgroundJobEventHandler<TEvent>
        {
            var eventName = GetEventKey<TEvent>();
            var eventHandlerType = typeof(TEventHandler);

            if (!HasEventSubscriptionFor<TEvent>())
            {
                _eventHandlerMap.Add(eventName, new List<Type>());
            }

            _eventHandlerMap.TryGetValue(eventName, out var eventSubscriptions);

            if (eventSubscriptions.Any(type => type.Equals(eventHandlerType)))
            {
                throw new ArgumentException(
                    $"Handler Type {eventHandlerType.Name} already registered for '{eventName}'",
                    nameof(eventHandlerType));
            }
            eventSubscriptions.Add(eventHandlerType);

            if (!_eventTypes.Contains(typeof(TEvent)))
            {
                _eventTypes.Add(typeof(TEvent));
            }
        }

        public void RemoveSubscription<TEvent, TEventHandler>()
            where TEvent : BackgroundJobEvent
            where TEventHandler : IBackgroundJobEventHandler<TEvent>
        {
            var eventName = GetEventKey<TEvent>();

            _eventHandlerMap.TryGetValue(eventName, out var eventSubscriptions);
            var subscriptionFound = eventSubscriptions.SingleOrDefault(type => type.Equals(typeof(TEventHandler)));
            if (Equals(subscriptionFound, null)) { return; }

            eventSubscriptions.Remove(subscriptionFound);
            if (!eventSubscriptions.Any())
            {
                _eventHandlerMap.Remove(eventName);
                RaiseEventRemoved(eventName);
            }
        }

        public Type GetEventHandlerTypeFor(Type eventType)
        {
            var eventName = eventType.Name;

            _eventHandlerMap.TryGetValue(eventName, out var eventSubscriptions);
            return eventSubscriptions.FirstOrDefault();
        }

        public ICollection<Type> GetEventHandlersFor(string eventName)
        {
            _eventHandlerMap.TryGetValue(eventName, out var eventHandlers);
            return eventHandlers.ToList();
        }

        public void ClearSubscriptions()
        {
            _eventHandlerMap.Clear();
        }

        public bool HasEventSubscriptionFor(string eventName)
        {
            return _eventHandlerMap.ContainsKey(eventName);
        }

        public bool HasEventSubscriptionFor<TEvent>()
            where TEvent : BackgroundJobEvent
        {
            var eventKey = GetEventKey<TEvent>();
            return _eventHandlerMap.ContainsKey(eventKey);
        }

        public string GetEventKey<TEvent>()
            where TEvent : BackgroundJobEvent
        {
            return typeof(TEvent).Name;
        }

        private void RaiseEventRemoved(string eventName)
        {
            var handler = SubscriptionRemoved;
            handler?.Invoke(this, eventName);
        }

        //private readonly IBackgroundJobConfig _config;

        //public BackgroundJobSubscription(
        //    IBackgroundJobConfig config)
        //{
        //    _config = config;
        //}

        //public void Subscribe(IServiceCollection serviceCollection)
        //{
        //    var serviceScopeFactory = serviceCollection
        //        .BuildServiceProvider()
        //        .GetRequiredService<IServiceScopeFactory>();

        //    serviceCollection.AddHangfire(config =>
        //    {
        //        config.UsePostgreSqlStorage(_config.ConnectionString);
        //        //config.UseActivator(new BackgroundJobHangfireActivator(serviceScopeFactory));
        //    });

        //    //var serviceProvider = serviceCollection
        //    //    .BuildServiceProvider()
        //    //    .GetRequiredService<IServiceProvider>();

        //    //GlobalConfiguration
        //    //    .Configuration
        //    //    .UseActivator(new BackgroundJobHangfireActivator(serviceScopeFactory));

        //    serviceCollection.AddHangfireServer(config =>
        //    {
        //        //config.Activator = new BackgroundJobHangfireActivator(serviceScopeFactory);
        //    });
        //}

        //public void Unsubscribe()
        //{
        //    // TODO(apascual): Do the stop of hangfire event here
        //}
    }
}

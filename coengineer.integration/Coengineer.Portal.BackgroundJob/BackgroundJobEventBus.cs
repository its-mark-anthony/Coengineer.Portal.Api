using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Coengineer.Portal.Shared;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.BackgroundJob
{
    public class BackgroundJobEventBus : IBackgroundJobEventBus
    {
        private event EventHandler<BackgroundJobEvent> BackgroundJobPublished;

        private readonly ILogger<BackgroundJobEventBus> _logger;
        private readonly IBackgroundJobSubscriptions _subscriptionManager;

        //private readonly IBackgroundJobClient _backgroundJobClient;
        private readonly IServiceScopeFactory _scopeFactory;

        public BackgroundJobEventBus(
            IServiceScopeFactory scopeFactory,
            IServiceCollection serviceCollection,

            ILogger<BackgroundJobEventBus> logger,
            IBackgroundJobConfig backgroundJobConfig,
            IBackgroundJobSubscriptions backgroundJobSubscriptions)
        {
            _logger = logger;
            _subscriptionManager = backgroundJobSubscriptions 
                ?? throw new ArgumentNullException(nameof(backgroundJobSubscriptions));

            _scopeFactory = scopeFactory;

            // TODO: We dont use hangfire for now
            //InitializeHangfireSetup(serviceCollection, backgroundJobConfig);
            BackgroundJobPublished += OnBackgroundJobReceived;
        }

        public void Publish(BackgroundJobEvent @event)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                var userContext = (IUserContext)scope.ServiceProvider
                    .GetRequiredService(typeof(IUserContext));
                if (!string.IsNullOrWhiteSpace(userContext.Email))
                {
                    @event.SerializedUserContext = userContext.SerializeEntity();
                }
            }
            BackgroundJobPublished.Invoke(this, @event);
        }

        public void Subscribe<TEvent, TEventHandler>()
            where TEvent : BackgroundJobEvent
            where TEventHandler : IBackgroundJobEventHandler<TEvent>
        {
            var eventName = _subscriptionManager.GetEventKey<TEvent>();
            _logger.LogInformation("Subscribing to event {EventName} with {EventHandler}", 
                eventName, 
                typeof(TEventHandler).Name);

            _subscriptionManager.AddSubscription<TEvent, TEventHandler>();
        }

        public void Unsubscribe<TEvent, TEventHandler>()
            where TEvent : BackgroundJobEvent
            where TEventHandler : IBackgroundJobEventHandler<TEvent>
        {
            var eventName = _subscriptionManager.GetEventKey<TEvent>();
            _logger.LogInformation("Unsubscribing from event {EventName}", eventName);

            _subscriptionManager.RemoveSubscription<TEvent, TEventHandler>();
        }

        //private void InitializeHangfireSetup(
        //    IServiceCollection serviceCollection,
        //    IBackgroundJobConfig backgroundJobConfig)
        //{
        //    serviceCollection.AddHangfire(config =>
        //        config.UsePostgreSqlStorage(backgroundJobConfig.ConnectionString));

        //    serviceCollection.AddHangfireServer();
        //}

        private void OnBackgroundJobReceived(object sender, BackgroundJobEvent eventArgs)
        {
            try
            {
                var eventName = eventArgs.GetType().Name;

                if (!_subscriptionManager.HasEventSubscriptionFor(eventName))
                {
                    _logger.LogWarning("No subscription for Background Job event: {EventName}", eventName);
                    return;
                }

                using (var scope = _scopeFactory.CreateScope())
                {
                    // Update user context based on provided json string
                    var userContext = (IUserContext)scope.ServiceProvider
                        .GetRequiredService(typeof(IUserContext));
                    if (!string.IsNullOrWhiteSpace(eventArgs.SerializedUserContext))
                    {
                        var hangfireUserContext = eventArgs.SerializedUserContext
                            .DeserializeEntity<BackgroundJobUserContext>();
                        userContext.Assign(hangfireUserContext);
                    }

                    // Iterate all subscriptions
                    var subscriptions = _subscriptionManager
                        .GetEventHandlersFor(eventName)
                        .ToList();

                    subscriptions.ForEach(subscription =>
                    {
                        var eventHandlerType = _subscriptionManager.GetEventHandlerTypeFor(eventArgs.GetType());
                        var eventHandlerService = scope.ServiceProvider.GetRequiredService(eventHandlerType);
                        if (Equals(eventHandlerService, null))
                        {
                            _logger.LogError("----- ERROR Unable to find the service. Please register it as Transient.");
                            return;
                        }

                        var handleMethod = eventHandlerType.GetMethod("HandleAsync");
                        handleMethod.Invoke(eventHandlerService, new object[] { eventArgs });
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "----- ERROR Processing background job \"{Message}\"", eventArgs.Id);
            }
        }

        /// <summary>
        /// TODO(apascual): This is pending for now. The Hangfire is setup but no one is using it.
        /// Call this one under OnBackgroundJobReceived and use the backgroundJobClient of Hangfire
        /// </summary>
        /// <param name="eventArgs"></param>
        public void ExecuteInsideHangfireMethod(BackgroundJobEvent eventArgs)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                var userContext = (IUserContext)scope.ServiceProvider
                    .GetRequiredService(typeof(IUserContext));
                if (!string.IsNullOrWhiteSpace(eventArgs.SerializedUserContext))
                {
                    var hangfireUserContext = eventArgs.SerializedUserContext
                        .DeserializeEntity<BackgroundJobUserContext>();
                    userContext.Assign(hangfireUserContext);
                }

                var eventHandlerType = _subscriptionManager.GetEventHandlerTypeFor(eventArgs.GetType());
                var eventHandlerService = scope.ServiceProvider.GetRequiredService(eventHandlerType);
                if (Equals(eventHandlerService, null))
                {
                    _logger.LogError("----- ERROR Unable to find the handler service provided. Please register it as a Service.");
                    //continue;
                }

                var handleMethod = eventHandlerType.GetMethod("HandleAsync");
                handleMethod.Invoke(eventHandlerService, new object[] { eventArgs });
            }
        }
    }
}

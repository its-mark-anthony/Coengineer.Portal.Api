using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using NodaTime;
using Polly;
using Polly.Retry;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Client.Exceptions;

namespace Coengineer.Portal.EventBus.RabbitMQ
{
    public class EventBusRabbitMQ : IEventBus
    {
        const string BROKER_NAME = "coengineer_portal_api_event_bus";

        private readonly IRabbitMqConnectionManager _connectionManager;
        private readonly ILogger<EventBusRabbitMQ> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly IEventSubscriptionsManager _subscriptionManager;

        private string _exchangeName;
        private string _queueName;
        private int _retryCount;
        private IModel _consumerChannel;

        public EventBusRabbitMQ(
            IRabbitMqConnectionManager connectionManager,
            ILogger<EventBusRabbitMQ> logger,
            IEventSubscriptionsManager subscriptionManager,
            IServiceProvider serviceProvider,
            string exchangeName,
            string queueName = null,
            int retryCount = 5)
        {
            _connectionManager = connectionManager ?? throw new ArgumentNullException(nameof(connectionManager));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _subscriptionManager = subscriptionManager ?? throw new ArgumentNullException(nameof(subscriptionManager));
            _serviceProvider = serviceProvider;
            _exchangeName = exchangeName ?? BROKER_NAME;
            _queueName = $"{queueName}-{NodatimeUtility.GetTimestamp(Instant.FromDateTimeOffset(DateTimeOffset.Now))}";
            _retryCount = retryCount;
            _consumerChannel = CreateConsumerChannel();
            _subscriptionManager.SubscriptionRemoved += OnSubscriptionRemoved;
        }

        public void Publish(IntegrationEvent @event)
        {
            if (!_connectionManager.IsConnected)
            {
                _connectionManager.TryConnect();
            }

            var policy = RetryPolicy.Handle<BrokerUnreachableException>()
                .Or<SocketException>()
                .WaitAndRetry(_retryCount, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)), (ex, time) =>
                {
                    _logger.LogWarning(ex, "Could not publish event: {EventId} after {Timeout}s ({ExceptionMessage})", @event.Id, $"{time.TotalSeconds:n1}", ex.Message);
                });

            var eventName = @event.GetType().Name;

            _logger.LogTrace("Creating RabbitMQ channel to publish event: {EventId} ({EventName})", @event.Id, eventName);

            using (var channel = _connectionManager.CreateModel())
            {
                _logger.LogTrace("Declaring RabbitMQ exchange to publish event: {EventId}", @event.Id);

                channel.ExchangeDeclare(exchange: _exchangeName, type: "direct");

                var message = @event.SerializeEntity<object>();
                var body = Encoding.UTF8.GetBytes(message);

                policy.Execute(() =>
                {
                    var properties = channel.CreateBasicProperties();
                    properties.DeliveryMode = 2; // persistent

                    _logger.LogTrace("Publishing event to RabbitMQ: {EventId}", @event.Id);

                    channel.BasicPublish(
                        exchange: _exchangeName,
                        routingKey: eventName,
                        mandatory: true,
                        basicProperties: properties,
                        body: body);
                });
            }
        }

        public void Subscribe<TEvent, TEventHandler>()
            where TEvent : IntegrationEvent
            where TEventHandler : IIntegrationEventHandler<TEvent>
        {
            var eventName = _subscriptionManager.GetEventKey<TEvent>();
            TrySubscription(eventName);

            _logger.LogInformation("Subscribing to event {EventName} with {EventHandler}", eventName, typeof(TEventHandler).Name);

            _subscriptionManager.AddSubscription<TEvent, TEventHandler>();
            StartBasicConsume();
        }

        public void Unsubscribe<TEvent, TEventHandler>()
            where TEvent : IntegrationEvent
            where TEventHandler : IIntegrationEventHandler<TEvent>
        {
            var eventName = _subscriptionManager.GetEventKey<TEvent>();

            _logger.LogInformation("Unsubscribing from event {EventName}", eventName);

            _subscriptionManager.RemoveSubscription<TEvent, TEventHandler>();
        }

        private void TrySubscription(string eventName)
        {
            if (_subscriptionManager.HasEventSubscriptionFor(eventName)) { return; }

            if (!_connectionManager.IsConnected)
            {
                _connectionManager.TryConnect();
            }

            using (var channel = _connectionManager.CreateModel())
            {
                channel.QueueBind(
                    queue: _queueName,
                    exchange: _exchangeName,
                    routingKey: eventName);
            }
        }

        private IModel CreateConsumerChannel()
        {
            if (!_connectionManager.IsConnected)
            {
                _connectionManager.TryConnect();
            }

            _logger.LogTrace("Creating RabbitMQ consumer channel");

            var channel = _connectionManager.CreateModel();
            if (channel == null) { return null;  }

            channel.ExchangeDeclare(
                exchange: _exchangeName,
                type: "direct");

            channel.QueueDeclare(
                queue: _queueName,
                durable: true,
                exclusive: true,
                autoDelete: true,
                arguments: null);

            channel.CallbackException += (sender, eventInfo) =>
            {
                _logger.LogWarning(eventInfo.Exception, "Recreating RabbitMQ consumer channel");

                _consumerChannel.Dispose();
                _consumerChannel = CreateConsumerChannel();
                StartBasicConsume();
            };

            return channel;
        }

        private void StartBasicConsume()
        {
            _logger.LogTrace("Starting RabbitMQ basic consume");

            if (_consumerChannel != null)
            {
                var consumer = new AsyncEventingBasicConsumer(_consumerChannel);

                consumer.Received += OnConsumerReceived;

                _consumerChannel.BasicConsume(
                    queue: _queueName,
                    autoAck: false,
                    consumer: consumer);
            }
            else
            {
                _logger.LogError("StartBasicConsume can't call on _consumerChannel == null");
            }
        }

        private async Task OnConsumerReceived(object sender, BasicDeliverEventArgs eventArgs)
        {
            var eventName = eventArgs.RoutingKey;
            var message = Encoding.UTF8.GetString(eventArgs.Body.Span);

            try
            {
                if (!_subscriptionManager.HasEventSubscriptionFor(eventName))
                {
                    _logger.LogWarning("No subscription for RabbitMQ event: {EventName}", eventName);
                    return;
                }

                var subscriptions = _subscriptionManager.GetEventHandlersFor(eventName);
                foreach (var subscription in subscriptions)
                {
                    var handler = subscription.HandlerType;
                    if (Equals(handler, null)) continue;

                    var eventHandlerService = _serviceProvider.GetService(subscription.HandlerType);
                    if (Equals(eventHandlerService, null)) continue;

                    var eventType = _subscriptionManager.GetEventTypeFor(eventName);
                    var integrationEvent = message.DeserializeEntity(eventType);
                    var eventHandlerType = typeof(IIntegrationEventHandler<>).MakeGenericType(eventType);

                    await Task.Yield();
                    await (Task)eventHandlerType.GetMethod("Handle").Invoke(eventHandlerService, new object[] { integrationEvent });
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "----- ERROR Processing message \"{Message}\"", message);
            }

            // Even on exception we take the message off the queue.
            // in a REAL WORLD app this should be handled with a Dead Letter Exchange (DLX). 
            // For more information see: https://www.rabbitmq.com/dlx.html
            _consumerChannel.BasicAck(eventArgs.DeliveryTag, multiple: false);
        }

        private void OnSubscriptionRemoved(object sender, string eventName)
        {
            if (!_connectionManager.IsConnected)
            {
                _connectionManager.TryConnect();
            }

            using (var channel = _connectionManager.CreateModel())
            {
                channel.QueueUnbind(
                    queue: _queueName,
                    exchange: _exchangeName,
                    routingKey: eventName);

                if (_subscriptionManager.IsEmpty)
                {
                    _queueName = string.Empty;
                    _consumerChannel.Close();
                }
            }
        }
    }
}

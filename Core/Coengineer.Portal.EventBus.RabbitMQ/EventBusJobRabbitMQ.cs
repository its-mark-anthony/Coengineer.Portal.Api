using System;
using System.Net.Sockets;
using System.Text;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using Polly;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;

namespace Coengineer.Portal.EventBus.RabbitMQ
{
    public class EventBusJobRabbitMQ : IEventBusJob
    {
        private readonly IRabbitMqConnectionManager _connectionManager;
        private readonly ILogger<EventBusJobRabbitMQ> _logger;

        private string _consumerExchange;
        private string _consumerQueue;

        private int _retryCount;
        private IModel _consumerChannel;

        public EventBusJobRabbitMQ(
            IRabbitMqConnectionManager connectionManager,
            ILogger<EventBusJobRabbitMQ> logger,
            string consumerExchange,
            string consumerQueue,
            int retryCount = 5)
        {
            _connectionManager = connectionManager ?? throw new ArgumentNullException(nameof(connectionManager));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _consumerExchange = consumerExchange;
            _consumerQueue = consumerQueue;
            _retryCount = retryCount;

            _consumerChannel = CreateConsumerChannel();
        }

        public void Publish<TData>(string routingKey, TData data)
        {
            if (!_connectionManager.IsConnected)
            {
                _connectionManager.TryConnect();
            }

            var policy = Policy.Handle<BrokerUnreachableException>()
                .Or<SocketException>()
                .WaitAndRetry(_retryCount, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)), (ex, time) =>
                {
                    _logger.LogWarning(ex, "Could not publish event: {EventId} after {Timeout}s ({ExceptionMessage})", 
                        routingKey, 
                        $"{time.TotalSeconds:n1}", 
                        ex.Message);
                });

            using (var channel = _connectionManager.CreateModel())
            {
                channel.ExchangeDeclare(
                    exchange: _consumerExchange,
                    type: "direct");

                var message = data.SerializeEntity<object>();
                var body = Encoding.UTF8.GetBytes(message);

                policy.Execute(() =>
                {
                    var properties = channel.CreateBasicProperties();
                    properties.DeliveryMode = 2; // persistent

                    _logger.LogTrace("Publishing event to RabbitMQ: {EventId}", routingKey);

                    channel.BasicPublish(
                        exchange: _consumerExchange,
                        routingKey: routingKey,
                        mandatory: true,
                        basicProperties: properties,
                        body: body);
                });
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
            if (channel == null) { return null; }

            channel.ExchangeDeclare(
                exchange: _consumerExchange,
                type: "direct");

            channel.QueueDeclare(
                queue: _consumerQueue,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            channel.CallbackException += (sender, eventInfo) =>
            {
                _logger.LogWarning(eventInfo.Exception, "Recreating RabbitMQ consumer channel");

                _consumerChannel.Dispose();
                _consumerChannel = CreateConsumerChannel();
            };

            return channel;
        }
    }
}

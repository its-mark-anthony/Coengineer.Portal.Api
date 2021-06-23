using System;
using System.Collections.Generic;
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

        private string _consumerTopicExchange;

        private int _retryCount;

        public EventBusJobRabbitMQ(
            IRabbitMqConnectionManager connectionManager,
            ILogger<EventBusJobRabbitMQ> logger,
            string consumerTopicExchange,
            int retryCount = 5)
        {
            _connectionManager = connectionManager ?? throw new ArgumentNullException(nameof(connectionManager));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _consumerTopicExchange = consumerTopicExchange;
            _retryCount = retryCount;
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
                var message = data.SerializeEntity<object>();
                var body = Encoding.UTF8.GetBytes(message);

                policy.Execute(() =>
                {
                    var properties = channel.CreateBasicProperties();
                    properties.Expiration = "10000";
                    properties.Persistent = false;
                    properties.Headers = new Dictionary<string, object>()
                    {
                        { "Type", "System" }
                    };

                    _logger.LogTrace("Publishing event to RabbitMQ: {EventId}", routingKey);

                    channel.BasicPublish(
                        exchange: _consumerTopicExchange,
                        routingKey: routingKey,
                        basicProperties: properties,
                        body: body);
                });
            }
        }
    }
}

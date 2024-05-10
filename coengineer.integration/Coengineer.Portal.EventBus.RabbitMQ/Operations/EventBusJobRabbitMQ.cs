using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using Polly;
using RabbitMQ.Client.Exceptions;

namespace Coengineer.Portal.EventBus.RabbitMQ
{
    public class EventBusJobRabbitMQ(
        IRabbitStompConnectionManager connectionManager,
        ILogger<EventBusJobRabbitMQ> logger,
        int retryCount = 10) : IEventBusJob
    {
        private readonly IRabbitStompConnectionManager connectionManager = connectionManager ?? throw new ArgumentNullException(nameof(connectionManager));
        private readonly ILogger<EventBusJobRabbitMQ> logger = logger ?? throw new ArgumentNullException(nameof(logger));
        private readonly int retryCount = retryCount;

        public void Publish<TData>(string routingKey, TData data)
        {
            if (!connectionManager.IsConnected)
            {
                connectionManager.TryConnect();
            }

            var policy = Policy.Handle<BrokerUnreachableException>()
                .Or<SocketException>()
                .WaitAndRetry(retryCount, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)), (ex, time) =>
                {
                    logger.LogWarning(ex, "Could not publish event: {EventId} after {Timeout}s ({ExceptionMessage})",
                        routingKey,
                        $"{time.TotalSeconds:n1}",
                        ex.Message);
                });

            // Add using here to close the connection immediately after sending the message.
            var channel = connectionManager.CreateModel();
            var message = data.SerializeEntity<object>();
            var body = Encoding.UTF8.GetBytes(message);

            policy.Execute(() =>
            {
                logger.LogTrace("Publishing event to RabbitMQ: {EventId}", routingKey);

                var destinationRoute = $"/topic/{routingKey}";
                channel.SendAsync(message, destinationRoute, new Dictionary<string, string>())
                    .ConfigureAwait(false).GetAwaiter().GetResult();
            });
        }
    }
}

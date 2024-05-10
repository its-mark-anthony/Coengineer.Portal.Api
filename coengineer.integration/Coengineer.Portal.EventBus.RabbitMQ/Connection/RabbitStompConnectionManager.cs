using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using Microsoft.Extensions.Logging;
using Netina.Stomp.Client;
using Netina.Stomp.Client.Interfaces;
using Netina.Stomp.Client.Messages;
using Netina.Stomp.Client.Utils;
using Polly;
using RabbitMQ.Client.Exceptions;

namespace Coengineer.Portal.EventBus.RabbitMQ
{
    public class RabbitMqStompConnection(
        ILogger<RabbitMqStompConnection> logger,
        RabbitStompConfig config,
        int retryCount = 10) : IRabbitStompConnectionManager
    {
        private readonly RabbitStompConfig config = config;
        private readonly ILogger<RabbitMqStompConnection> logger = logger;
        private readonly int retryCount = retryCount;

        private IStompClient _stompClient;
        private bool _disposed;
        private readonly object _syncRoot = new();

        public bool IsConnected => _stompClient?.StompState == StompConnectionState.Open;

        public IStompClient CreateModel()
        {
            if (!IsConnected)
            {
                throw new InvalidOperationException("No RabbitMQ stomp connections are available to perform this action");
            }

            return _stompClient;
        }

        public void Dispose()
        {
            if (_disposed) return;

            _disposed = true;

            try
            {
                _stompClient.Dispose();
            }
            catch (IOException ex)
            {
                logger.LogCritical(ex.ToString());
            }
        }

        public bool TryConnect()
        {
            logger.LogInformation("RabbitMQ Stomp Client is trying to connect");

            lock (_syncRoot)
            {
                var policy = Policy.Handle<SocketException>()
                    .Or<BrokerUnreachableException>()
                    .WaitAndRetry(retryCount, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)), (ex, time) =>
                    {
                        logger.LogWarning(ex, "RabbitMQ Stomp Client could not connect after {TimeOut}s ({ExceptionMessage})", $"{time.TotalSeconds:n1}", ex.Message);
                    });

                policy.Execute(() =>
                {
                    _stompClient = new StompClient(config.Host);

                    var headers = new Dictionary<string, string>
                    {
                        { "login", config.User },
                        { "passcode", config.Password }
                    };
                    _stompClient.ConnectAsync(headers).ConfigureAwait(false).GetAwaiter().GetResult();
                });

                if (IsConnected)
                {
                    _stompClient.OnError += OnConnectionError;

                    logger.LogInformation($"RabbitMQ Stomp Client acquired a persistent connection to '{config.Host}' and is subscribed to failure events");
                    return true;
                }
                else
                {
                    logger.LogCritical("FATAL ERROR: RabbitMQ Stomp connections could not be created and opened");
                    return false;
                }
            }
        }

        private void OnConnectionError(object sender, StompMessage e)
        {
            if (_disposed) return;
            logger.LogWarning("A RabbitMQ Stomp connection throw exception. Trying to re-connect...");
            logger.LogError($"Exception details: {e.Command}: {e.Body}");

            TryConnect();
        }
    }
}

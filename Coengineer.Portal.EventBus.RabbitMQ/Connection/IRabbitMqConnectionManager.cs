using System;
using RabbitMQ.Client;

namespace Coengineer.Portal.EventBus.RabbitMQ
{
    public interface IRabbitMqConnectionManager : IDisposable
    {
        bool IsConnected { get; }

        bool TryConnect();

        IModel CreateModel();
    }
}

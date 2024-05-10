using System;
using Netina.Stomp.Client.Interfaces;

namespace Coengineer.Portal.EventBus.RabbitMQ
{
    public class RabbitStompConfig
    {
        public string Host { get; set; }
        public string User { get; set; }
        public string Password { get; set; }
    }

    public interface IRabbitStompConnectionManager : IDisposable
    {
        bool IsConnected { get; }
        bool TryConnect();
        IStompClient CreateModel();
    }
}

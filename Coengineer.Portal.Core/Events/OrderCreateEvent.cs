using System;
using Coengineer.Portal.EventBus;

namespace Coengineer.Portal.Core
{
    public class OrderCreateEvent : IntegrationEvent
    {
        public Guid OrderId { get; set; }

        public OrderCreateEvent() { }

        public OrderCreateEvent(Guid orderId)
        {
            OrderId = orderId;
        }
    }
}

using System;

namespace Coengineer.Portal.EventBus
{
    public class SubscriptionDetails
    {
        public SubscriptionDetails(Type handlerType)
        {
            HandlerType = handlerType;
        }

        public Type HandlerType { get; }
    }
}

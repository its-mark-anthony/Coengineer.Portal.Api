using System;
using NodaTime;

namespace Coengineer.Portal.EventBus
{
    public class IntegrationEvent
    {
        public Guid Id { get; private set; }

        public Instant CreationDate { get; private set; }

        public int? ExpirationInMs { get; protected set; }

        public string SerializedUserContext { get; set; }

        public IntegrationEvent()
        {
            Id = Guid.NewGuid();
            CreationDate = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow);
        }

        public IntegrationEvent(Guid id, Instant creationDate)
        {
            Id = id;
            CreationDate = creationDate;
        }
    }
}

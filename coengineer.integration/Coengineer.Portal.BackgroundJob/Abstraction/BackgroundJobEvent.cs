using System;
using NodaTime;

namespace Coengineer.Portal.BackgroundJob
{
    public class BackgroundJobEvent
    {
        public Guid Id { get; private set; }

        public Instant CreationDate { get; private set; }

        public string SerializedUserContext { get; set; }

        public BackgroundJobEvent()
        {
            Id = Guid.NewGuid();
            CreationDate = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow);
        }

        public BackgroundJobEvent(Guid id, Instant creationDate)
        {
            Id = id;
            CreationDate = creationDate;
        }
    }
}

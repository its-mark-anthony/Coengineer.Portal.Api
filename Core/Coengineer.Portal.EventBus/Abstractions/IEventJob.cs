using System;

namespace Coengineer.Portal.EventBus
{
    public interface IEventJob
    {
        Guid JobId { get; set; }
    }
}

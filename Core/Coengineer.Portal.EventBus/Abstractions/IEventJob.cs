using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.EventBus
{
    public interface IEventJob
    {
        Guid JobId { get; set; }

        JobType JobType { get; set; }

        object JobReferenceObject { get; set; }
    }
}

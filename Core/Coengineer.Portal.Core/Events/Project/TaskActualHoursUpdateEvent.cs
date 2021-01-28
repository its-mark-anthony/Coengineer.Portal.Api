using System.Collections.Generic;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Core
{
    public class TaskActualHoursUpdateEvent : IntegrationEvent
    {
        public IEnumerable<TaskDurationUpdateDto> TaskDurationUpdates { get; set; }
    }
}

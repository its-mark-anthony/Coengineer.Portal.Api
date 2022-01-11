using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Core
{
    public class NotifyJobEvent : IntegrationEvent
    {
        public JobSaveDto Job { get; set; }

        public NotifyJobEvent()
        {
            ExpirationInMs = 60000;
        }
    }
}

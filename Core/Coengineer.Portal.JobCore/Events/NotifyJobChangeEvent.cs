using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.JobCore
{
    /// <summary>
    /// Notifies the job change event on client side subscribers
    /// </summary>
    public class NotifyJobChangeEvent : IntegrationEvent
    {
        public JobDto Job { get; set; }
    }
}

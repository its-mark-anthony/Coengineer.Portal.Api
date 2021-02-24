using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Core
{
    /// <summary>
    /// Notifies the job change event on client side subscribers
    /// </summary>
    public class NotifyJobChangeEvent : IntegrationEvent
    {
        public JobDto Job { get; set; }
    }
}

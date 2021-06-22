using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.JobCore
{
    public class UpdateJobEvent : IntegrationEvent
    {
        public JobSaveDto Job { get; set; }

        public UpdateJobEvent()
        {
            ExpirationInMs = 60000;
        }
    }
}

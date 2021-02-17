using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Core
{
    public class CreateApprovalHistoryEvent : IntegrationEvent
    {
        public ApprovalHistoryCreateDto ApprovalHistoryCreate { get; set; }
    }
}

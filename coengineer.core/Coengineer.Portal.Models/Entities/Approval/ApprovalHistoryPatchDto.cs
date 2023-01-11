using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalHistoryPatchDto : IPatchable
    {
        public string Comment { get; set; }
    }
}

using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalQueueCriteriaDto : EntityBaseCriteria
    {
        public bool Others { get; set; }

        public ModuleCode EntityType { get; set; }
    }
}

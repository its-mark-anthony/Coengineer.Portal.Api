using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalHistoriesCriteriaDto : EntityBaseCriteria
    {
        public Guid? EntityId { get; set; }

        public Guid? UserId { get; set; }

        public ModuleCode? ModuleCode { get; set; }
    }
}

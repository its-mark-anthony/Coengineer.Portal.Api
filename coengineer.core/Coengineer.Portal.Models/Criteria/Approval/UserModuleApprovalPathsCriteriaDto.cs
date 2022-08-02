using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class UserModuleApprovalPathsCriteriaDto : BaseFilterCriteria
    {
        public Guid? UserId { get; set; }

        public EntityType? ModuleCode { get; set; }

        public IEnumerable<Guid> ApprovalPathIds { get; set; }
    }
}

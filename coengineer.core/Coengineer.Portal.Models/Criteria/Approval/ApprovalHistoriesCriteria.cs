using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalHistoriesCriteria : ApprovalHistoriesCriteriaDto
    {
        public bool LatestHistoryOnly { get; set; }

        public IEnumerable<Guid> EntityIds { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }

        public IEnumerable<Guid> EntityReferenceIds { get; set; }

        public IEnumerable<ApprovalStatus> EntityStatuses { get; set; }
    }
}

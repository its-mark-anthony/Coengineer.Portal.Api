using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ApproversCriteria : EntityBaseCriteria
    {
        public Guid? UserId { get; set; }

        public IEnumerable<Guid> ApproverIds { get; set; }
    }
}

using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class EntityStatusCriteria : EntityBaseCriteria
    {
        public ModuleCode ModuleCode { get; set; }

        public IEnumerable<Guid> EntityIds { get; set; }
        
        public IEnumerable<Guid> UserIds { get; set; }

        public IEnumerable<Guid> ApproverIds { get; set; }
    }
}
 
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProjectResourceAssignDto 
    {
        public Guid TaskId { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }
    }
}

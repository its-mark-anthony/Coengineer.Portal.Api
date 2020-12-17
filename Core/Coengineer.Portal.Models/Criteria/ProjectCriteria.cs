using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProjectCriteria
    {
        public Guid? Id { get; set; }

        public string Name { get; set; }

        public IEnumerable<Guid> Ids { get; set; }

        public IEnumerable<Guid> TaskIds { get; set; }
    }
}

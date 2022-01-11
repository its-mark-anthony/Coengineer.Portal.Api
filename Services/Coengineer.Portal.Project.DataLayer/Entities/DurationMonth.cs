using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Project.DataLayer
{
    public class DurationMonth : DbEntityBase
    {
        public string Month { get; set; }

        public Guid ProjectId { get; set; }

        public virtual Project Project { get; set; }
    }
}

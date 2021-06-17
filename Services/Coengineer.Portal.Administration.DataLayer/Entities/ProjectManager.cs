using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProjectManager : DbEntityBase
    {
        public Guid UserId { get; set; }

        public virtual User User { get; set; }

        public virtual ICollection<UserProjectManager> UserProjectManagers { get; set; }
    }
}

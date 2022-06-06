using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class UserProject : DbEntityBase
    {
        public Guid UserId { get; set; }

        public Guid ProjectId { get; set; }

        public virtual User User { get; set; }

        public virtual Project Project { get; set; }
    }
}

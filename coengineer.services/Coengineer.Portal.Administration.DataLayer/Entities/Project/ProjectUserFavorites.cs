using Coengineer.Portal.Core;
using System;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProjectUserFavorites : DbEntityBase
    {
        public Guid UserId { get; set; }
        public Guid ProjectId { get; set; }

        public virtual User User { get; set; }
        public virtual Project Project { get; set; }
    }
}

using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class UserProject : DbEntityBase
    {
        public Guid UserId { get; set; }

        public Guid ProjectId { get; set; }

        public virtual User User { get; set; }

        // The navigation property for the project is missing
        // because the will be obtained from microservice of the project
    }
}

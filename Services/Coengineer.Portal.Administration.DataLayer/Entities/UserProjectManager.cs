using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class UserProjectManager : DbEntityBase
    {
        public Guid ProjectManagerId { get; set; }

        public Guid ProjectId { get; set; }
    }
}

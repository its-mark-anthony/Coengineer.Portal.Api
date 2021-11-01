using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Project.DataLayer
{
    public class ClientEngagement : DbEntityBase
    {
        public ClientEngagementType Type { get; set; }

        public Guid ProjectId { get; set; }
    }
}

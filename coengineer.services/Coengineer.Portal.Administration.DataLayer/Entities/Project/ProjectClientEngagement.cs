using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProjectClientEngagement : DbEntityBase
    {
        public ClientEngagementType Type { get; set; }

        public Guid ProjectId { get; set; }
    }
}

using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class RoleDto : EntityBaseDto, IAutditableUpdate
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsSystemAdmin { get; set; }

        // Audit
        public Instant? UpdatedOn { get; set; }

        public Guid? UpdaterId { get; set; }

        public string UpdatedBy { get; set; }

    }
}

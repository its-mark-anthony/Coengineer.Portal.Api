using NodaTime;
using System;

namespace Coengineer.Portal.Core
{
    public class DbEntityBase : IDbEntity
    {
        public Guid Id { get; set; }

        public LocalDateTime CreatedOn { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }

        public LocalDateTime? UpdatedOn { get; set; }

        public Guid? UpdaterId { get; set; }

        public string UpdatedBy { get; set; }

        public bool IsDeleted { get; set; }
    }
}

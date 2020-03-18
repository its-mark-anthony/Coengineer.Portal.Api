using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public abstract class EntityBaseDto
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

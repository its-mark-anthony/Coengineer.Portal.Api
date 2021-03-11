using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public interface IAuditableCreate
    {
        Instant CreatedOn { get; set; }

        Guid? CreatorId { get; set; }

        string CreatedBy { get; set; }
    }
}

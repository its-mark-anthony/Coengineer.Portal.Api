using System;
using NodaTime;

namespace Coengineer.Portal.Core
{
    public interface IDbEntity
    {
        Guid Id { get; set; }

        Instant CreatedOn { get; set; }

        Guid? CreatorId { get; set; }

        string CreatedBy { get; set; }

        Instant? UpdatedOn { get; set; }

        Guid? UpdaterId { get; set; }

        string UpdatedBy { get; set; }
    }
}

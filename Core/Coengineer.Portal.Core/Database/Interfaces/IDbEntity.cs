using NodaTime;
using System;

namespace Coengineer.Portal.Core
{
    public interface IDbEntity
    {
        Guid Id { get; set; }

        LocalDateTime CreatedOn { get; set; }

        Guid? CreatorId { get; set; }

        string CreatedBy { get; set; }

        LocalDateTime? UpdatedOn { get; set; }

        Guid? UpdaterId { get; set; }

        string UpdatedBy { get; set; }
    }
}

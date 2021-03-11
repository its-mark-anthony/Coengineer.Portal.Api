using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public interface IAutditableUpdate
    {
        Instant? UpdatedOn { get; set; }             // RoleDto

        Guid? UpdaterId { get; set; }

        string UpdatedBy { get; set; }               // RoleDto
    }
}

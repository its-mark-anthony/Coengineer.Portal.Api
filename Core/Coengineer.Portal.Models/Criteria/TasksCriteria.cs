using System;

namespace Coengineer.Portal.Models
{
    public class TasksCriteria : EntityBaseCriteria
    {
        public Guid? ProjectId { get; set; }
    }
}

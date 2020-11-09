using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public abstract class EntityBaseCriteria
    {
        public Guid? Id { get; set; }

        public DbRequest Request { get; set; }
    }
}

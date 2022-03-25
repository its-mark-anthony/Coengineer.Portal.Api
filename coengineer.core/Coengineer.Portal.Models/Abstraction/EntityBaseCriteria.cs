using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Models
{
    [Obsolete("use BaseCriteria instead.")]
    public abstract class EntityBaseCriteria : ISearchCriteria
    {
        public Guid? Id { get; set; }

        public Paging Paging { get; set; }
    }
}

using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Models
{
    public abstract class EntityBaseCriteria : ISearchCriteria
    {
        public Guid? Id { get; set; }

        public Paging Paging { get; set; }

        [Obsolete("This property will be removed in the future.")]
        public string Keyword { get; set; }
    }
}

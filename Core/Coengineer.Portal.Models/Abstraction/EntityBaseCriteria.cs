using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public abstract class EntityBaseCriteria : ISearchCriteria
    {
        public Guid? Id { get; set; }

        public IEnumerable<Guid> Ids { get; set; }

        public IPaging Paging { get; set; }

        [Obsolete("This property will be removed in the future.")]
        public string Keyword { get; set; }
    }
}

using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public abstract class EntityBaseCriteria : ISearchCriteria
    {
        public Guid? Id { get; set; }

        public string Keyword { get; set; }
    }
}

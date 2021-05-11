using System;

namespace Coengineer.Portal.Shared
{
    public interface ISearchCriteria
    {
        Guid? Id { get; set; }

        IPaging Paging { get; set; }

        string Keyword { get; set; }
    }
}

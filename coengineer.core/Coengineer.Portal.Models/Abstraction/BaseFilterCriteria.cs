using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class BaseFilterCriteria : BaseCriteria, ISearchCriteria
    {
        public Paging Paging { get; set; }

        public Sorting Sorting { get; set; }
    }
}

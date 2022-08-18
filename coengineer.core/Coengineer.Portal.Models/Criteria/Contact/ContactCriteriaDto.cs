using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ContactCriteriaDto : BaseFilterCriteria
    {
        public ContactOrigin? Type { get; set; }
    }
}
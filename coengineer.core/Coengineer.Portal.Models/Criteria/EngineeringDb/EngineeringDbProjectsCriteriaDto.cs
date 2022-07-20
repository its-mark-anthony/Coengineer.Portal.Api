namespace Coengineer.Portal.Models
{
    public class EngineeringDbProjectsCriteriaDto : BaseFilterCriteria
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public bool? IsDeleted { get; set; }

        public bool? ShowDeleted { get; set; }
    }
}
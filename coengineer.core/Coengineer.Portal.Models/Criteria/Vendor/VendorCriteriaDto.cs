namespace Coengineer.Portal.Models
{
    public class VendorCriteriaDto : BaseFilterCriteria
    {
        public string Name { get; set; }

        public string SupplierReference { get; set; }

        public bool? IsActive { get; set; }
    }
}

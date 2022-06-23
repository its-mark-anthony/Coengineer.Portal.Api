namespace Coengineer.Portal.Models
{
    public class AssetCriteriaDto : BaseFilterCriteria
    {
        public string AssetName { get; set; }

        public bool GetById { get; set; }
    }
}
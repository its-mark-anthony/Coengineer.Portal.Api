using System;

namespace Coengineer.Portal.Models
{
    public class AssetCriteriaDto : BaseFilterCriteria
    {
        public Guid? ProjectId { get; set; }

        public string AssetName { get; set; }

        public bool GetById { get; set; }
    }
}
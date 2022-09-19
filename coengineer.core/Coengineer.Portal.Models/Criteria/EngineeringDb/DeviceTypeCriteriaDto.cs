using System;

namespace Coengineer.Portal.Models
{
    public class DeviceTypeCriteriaDto : BaseFilterCriteria
    {
        public bool GetById { get; set; }

        public string Type { get; set; }

        public string Description { get; set; }
    }
}
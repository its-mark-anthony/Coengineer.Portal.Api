using System;

namespace Coengineer.Portal.Models
{
    public class DeviceTypeIoCriteriaDto : BaseFilterCriteria
    {
        public Guid? DeviceTypeId { get; set; }

        public string IoType { get; set; }

        public string IoClassification { get; set; }

        public string IoDescription { get; set; }
    }
}
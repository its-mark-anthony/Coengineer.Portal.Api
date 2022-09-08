using System;

namespace Coengineer.Portal.Models
{
    public class DeviceTypeIoDto : EntityBaseDto
    {
        public Guid DeviceTypeId { get; set; }

        public string IoType { get; set; }

        public string IoClassification { get; set; }

        public string IoDescription { get; set; }

        public DeviceTypeDto DeviceType { get; set; }

    }
}

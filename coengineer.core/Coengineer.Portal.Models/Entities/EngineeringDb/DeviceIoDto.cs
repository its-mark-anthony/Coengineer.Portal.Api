using System;

namespace Coengineer.Portal.Models
{
    public class DeviceIoDto : EntityBaseDto
    {
        public Guid DeviceId { get; set; }

        public string IoType { get; set; }

        public string IoClassification { get; set; }

        public string IoDescription { get; set; }

        public DeviceDto Device { get; set; }

    }
}

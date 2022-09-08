using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class DeviceTypeDto : EntityBaseDto
    {
        public string Type { get; set; }

        public string Description { get; set; }

        public IEnumerable<DeviceTypeIoDto> DeviceTypeIos { get; set; }
    }
}

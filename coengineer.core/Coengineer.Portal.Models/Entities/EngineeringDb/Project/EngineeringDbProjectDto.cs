using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class EngineeringDbProjectDto : EntityBaseDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public bool Deleted { get; set; }

        public ICollection<DeviceDto> Devices { get; set; }
    }
}

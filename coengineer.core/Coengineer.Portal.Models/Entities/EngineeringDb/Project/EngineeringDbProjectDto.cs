using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class EngineeringDbProjectDto : EntityBaseDto , IDeletable
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsDeleted { get; set; }

        public ICollection<DeviceDto> Devices { get; set; }

        public ICollection<CableDto> Cables { get; set; }
    }
}

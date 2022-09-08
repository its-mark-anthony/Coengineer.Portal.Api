using Coengineer.Portal.Core;
using System.Collections.Generic;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public class DeviceType : DbEntityBase
    {
        public string Type { get; set; }

        public string Description { get; set; }

        public virtual ICollection<DeviceTypeIo> DeviceTypeIos { get; set; }
    }
}

using Coengineer.Portal.Core;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public class DeviceType : DbEntityBase
    {
        public string Type { get; set; }

        public string Description { get; set; }
    }
}

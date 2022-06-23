using Coengineer.Portal.Core;

namespace Coengineer.Portal.Icmd.DataLayer
{
    public class DeviceType : DbEntityBase
    {
        public string Type { get; set; }

        public string Description { get; set; }
    }
}

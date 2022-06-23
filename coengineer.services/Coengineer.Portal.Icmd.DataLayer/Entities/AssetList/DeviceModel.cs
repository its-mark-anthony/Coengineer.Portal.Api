using Coengineer.Portal.Core;

namespace Coengineer.Portal.Icmd.DataLayer
{
    public class DeviceModel : DbEntityBase
    {
        public string Model { get; set; }

        public string Description { get; set; }
    }
}

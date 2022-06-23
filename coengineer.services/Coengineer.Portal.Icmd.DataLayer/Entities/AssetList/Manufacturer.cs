using Coengineer.Portal.Core;

namespace Coengineer.Portal.Icmd.DataLayer
{
    public class Manufacturer : DbEntityBase
    {
        public string Name { get; set; }

        public string Description { get; set; }
    }
}

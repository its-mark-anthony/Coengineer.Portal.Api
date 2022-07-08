using Coengineer.Portal.Core;

namespace Coengineer.Portal.Electrical.DataLayer
{
    public class Manufacturer : DbEntityBase
    {
        public string Name { get; set; }

        public string Description { get; set; }
    }
}

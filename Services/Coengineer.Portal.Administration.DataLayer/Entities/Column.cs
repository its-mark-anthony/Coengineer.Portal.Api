using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Column : DbEntityBase
    {
        public string Field { get; set; }

        public string Name { get; set; }

        public DataType Type { get; set; }

        public EntityType EntityType { get; set; }
    }
}

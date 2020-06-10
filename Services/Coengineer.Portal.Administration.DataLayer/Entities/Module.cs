using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Module : DbEntityBase
    {
        public int Code { get; set; }

        public string Description { get; set; }
    }
}

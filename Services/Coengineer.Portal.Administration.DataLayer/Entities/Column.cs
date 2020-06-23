using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Column : DbEntityBase
    {
        public Guid ModuleId { get; set; }

        public string Name { get; set; }

        public int Type { get; set; }
    }
}

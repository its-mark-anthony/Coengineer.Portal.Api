using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Column : DbEntityBase
    {
        public Guid ModuleId { get; set; }

        public string Field { get; set; }

        public string Name { get; set; }

        public DataType Type { get; set; }

        public virtual Module Module { get; set; }
    }
}

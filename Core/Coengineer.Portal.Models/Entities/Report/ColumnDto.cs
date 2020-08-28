using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ColumnDto : EntityBaseDto
    {
        public Guid ModuleId { get; set; }

        public string Field { get; set; }

        public string Name { get; set; }

        public DataType Type { get; set; }

        public ModuleDto Module { get; set; }
    }
}

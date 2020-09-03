using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ColumnDto : EntityBaseDto
    {
        public string Field { get; set; }

        public string Name { get; set; }

        public DataType Type { get; set; }

        public EntityType EntityType { get; set; }
    }
}

using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ModuleTemplateColumnDto : EntityBaseDto
    {
        public Guid ModuleTemplateGroupId { get; set; }

        public string FieldName { get; set; }

        public Guid ColumnId { get; set; }

        public DataOperator Operator { get; set; }

        public ColumnDto Column { get; set; }

        public int DisplayOrder { get; set; }
    }
}

using System;

namespace Coengineer.Portal.Models
{
    public class ModuleTemplateFilterDto : EntityBaseDto
    {
        public int DisplayOrder { get; set; }

        public string FieldName { get; set; }

        public Guid ModuleTemplateFilterGroupId { get; set; }

        public Guid ColumnId { get; set; }

        public virtual ColumnDto Column { get; set; }
    }
}

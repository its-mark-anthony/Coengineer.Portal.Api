using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ModuleTemplateFilter : DbEntityBase
    {
        public int DisplayOrder { get; set; }

        public string FieldName { get; set; }

        public Guid ModuleTemplateFilterGroupId { get; set; }

        public Guid ColumnId { get; set; }

        public virtual Column Column { get; set; }
    }
}

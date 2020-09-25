using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ModuleTemplateColumnSaveDto
    {
        public Guid Id { get; set; }

        public Guid ModuleTemplateId { get; set; }

        public Guid ColumnId { get; set; }

        public DataOperator Operator { get; set; }
    }
}

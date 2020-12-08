using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ReportFilterDto : EntityBaseDto
    {
        public Guid ColumnId { get; set; }

        public string FieldName { get; set; }

        public int DisplayOrder { get; set; }

        public ColumnDto Column { get; set; }

        public IEnumerable<OptionItemDto> Options { get; set; }
    }
}

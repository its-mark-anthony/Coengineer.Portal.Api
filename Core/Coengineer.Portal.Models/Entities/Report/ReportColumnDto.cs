using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportColumnDto : EntityBaseDto
    {
        public Guid ReportId { get; set; }

        public Guid ColumnId { get; set; }

        public DataOperator Operator { get; set; }

        public ColumnDto Column { get; set; }

        public int DisplayOrder { get; set; }

        public IEnumerable<KeyValuePair<string, string>>  OptionItems { get; set; }
    }
}

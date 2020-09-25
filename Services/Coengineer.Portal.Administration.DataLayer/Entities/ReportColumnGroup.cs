using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ReportColumnGroup : DbEntityBase
    {
        public Guid ReportId { get; set; }

        public int DisplayOrder { get; set; }

        public string Name { get; set; }

        public DataType Type { get; set; }

        public IEnumerable<ReportColumn> ReportColumns { get; set; }
    }
}

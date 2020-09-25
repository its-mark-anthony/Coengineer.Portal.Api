using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportColumnGroupDto : EntityBaseDto
    {
        public Guid ReportId { get; set; }

        public int DisplayOrder { get; set; }

        public string Name { get; set; }

        public DataType Type { get; set; }

        public IEnumerable<ReportColumnDto> ReportColumns { get; set; }
    }
}

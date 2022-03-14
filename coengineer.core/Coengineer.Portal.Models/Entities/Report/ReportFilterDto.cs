using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportFilterDto : EntityBaseDto
    {
        public int DisplayOrder { get; set; }

        public string FieldName { get; set; }

        public string DisplayName { get; set; }

        public DataType DataType { get; set; }

        public ICollection<OptionItemDto> Options { get; set; }
    }
}

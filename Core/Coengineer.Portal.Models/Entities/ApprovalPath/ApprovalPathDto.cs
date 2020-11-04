using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathDto : EntityBaseDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public IEnumerable<ApprovalPathItemDto> ApprovalPathItems { get; set; }
    }
}

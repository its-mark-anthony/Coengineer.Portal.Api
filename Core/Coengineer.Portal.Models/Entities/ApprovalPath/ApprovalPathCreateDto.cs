using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathCreateDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public IEnumerable<ApprovalPathItemCreateDto> ApprovalPathItems { get; set; }
    }
}

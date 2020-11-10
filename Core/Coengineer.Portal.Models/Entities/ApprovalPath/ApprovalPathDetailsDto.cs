using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathDetailsDto : ApprovalPathDto
    {
        public IEnumerable<ApprovalPathItemDto> ApprovalPathItems { get; set; }
    }
}

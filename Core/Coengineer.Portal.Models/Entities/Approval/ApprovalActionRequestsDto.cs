using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ApprovalActionRequestsDto : JobReferenceDto
    {
        public IList<ApprovalActionRequestDto> Data { get; set; }
    }
}

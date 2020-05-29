using System;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathDto : EntityBaseDto
    {
        public int SequenceNumber { get; set; }

        public Guid CompanyId { get; set; }

        public Guid DepartmentId { get; set; }

        public Guid ApproverId { get; set; }
    }
}

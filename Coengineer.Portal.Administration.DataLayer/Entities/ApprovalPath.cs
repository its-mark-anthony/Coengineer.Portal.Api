using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ApprovalPath : DbEntityBase
    {
        public int SequenceNumber { get; set; }

        public Guid CompanyId { get; set; }

        public Guid DepartmentId { get; set; }

        public Guid ApproverId { get; set; }
    }
}

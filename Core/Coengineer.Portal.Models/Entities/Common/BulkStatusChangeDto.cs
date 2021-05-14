using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class BulkStatusChangeDto
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public ApprovalStatus ApprovalStatus { get; set; }
    }
}

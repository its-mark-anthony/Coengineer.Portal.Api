using System;

namespace Coengineer.Portal.Models
{
    public class ApproverUpdateDto
    {
        public Guid UserId { get; set; }

        public ApprovalPathUpdateDto ApprovalPath { get; set; }
    }
}

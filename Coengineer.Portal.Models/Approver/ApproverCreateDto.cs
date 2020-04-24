using System;

namespace Coengineer.Portal.Models
{
    public class ApproverCreateDto
    {
        public Guid UserId { get; set; }

        public ApprovalPathCreateDto ApprovalPath { get; set; }
    }
}

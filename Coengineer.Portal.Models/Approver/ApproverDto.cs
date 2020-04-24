using System;

namespace Coengineer.Portal.Models
{
    public class ApproverDto : EntityBaseDto
    {
        public Guid UserId { get; set; }

        public ApprovalPathDto ApprovalPath { get; set; }

        public UserDto User { get; set; }
    }
}

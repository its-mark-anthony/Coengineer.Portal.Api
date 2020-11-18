using System;

namespace Coengineer.Portal.Models
{
    public class ApproverDto : EntityBaseDto
    {
        public Guid UserId { get; set; }

        public UserDto User { get; set; }

        public string Name => User?.FullName;
    }
}

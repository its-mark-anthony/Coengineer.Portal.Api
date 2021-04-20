using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models.Entities
{
    public class ApprovalPathUserDetailsDto
    {
        public ApprovalPathDetailsDto PathDetails { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }
    }
}

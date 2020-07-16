using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathSaveDto
    {
        public Guid Id { get; set; }

        public string Description { get; set; }

        public IEnumerable<ApprovalPathItemSaveDto> ApprovalPathItems { get; set; }
    }
}

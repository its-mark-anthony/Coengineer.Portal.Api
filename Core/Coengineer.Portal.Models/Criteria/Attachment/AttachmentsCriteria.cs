using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class AttachmentsCriteria : AttachmentsCriteriaDto
    {
        public IEnumerable<Guid> Ids { get; set; }
    }
}

using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimeoffBulkStatusUpdateDto : TimeoffStatusUpdateDto
    {
        public IEnumerable<Guid> Ids { get; set; }
    }
}

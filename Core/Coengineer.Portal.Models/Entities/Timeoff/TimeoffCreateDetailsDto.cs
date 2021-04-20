using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimeoffCreateDetailsDto : TimeoffCreateDto
    {
        public IEnumerable<Guid> Ids { get; set; }
    }
}

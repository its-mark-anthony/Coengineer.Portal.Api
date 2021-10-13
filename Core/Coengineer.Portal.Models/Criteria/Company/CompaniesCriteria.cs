using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class CompaniesCriteria : CompaniesCriteriaDto
    {
        public IEnumerable<Guid> Ids { get; set; }
    }
}

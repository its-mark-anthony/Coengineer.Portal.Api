using System;
using Coengineer.Portal.Core;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class CompanyHoliday : DbEntityBase
    {
        public Guid CompanyId { get; set; }

        public Instant Date { get; set; }

        public string Description { get; set; }

        public virtual Company Company { get; set; }
    }
}

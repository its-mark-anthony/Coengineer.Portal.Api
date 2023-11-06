using System;
using Coengineer.Portal.Core;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class CompanyHoliday : DbEntityBase
    {
        /* Company Id coming from authentication */
        public Guid CompanyId { get; set; }

        public Instant Date { get; set; }

        public string Description { get; set; }
    }
}

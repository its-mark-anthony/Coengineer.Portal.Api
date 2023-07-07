using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Employment : DbEntityBase
    {
        public Guid UserId { get; set; }
        public EmploymentType Type { get; set; }

        public virtual User User { get; set; }
    }
}
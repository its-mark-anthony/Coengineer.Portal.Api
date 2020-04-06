using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Approver.DataLayer
{
    public class Approver : DbEntityBase
    {
        public Guid UserId { get; set; }
    }
}

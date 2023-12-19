using Coengineer.Portal.Core;
using System;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProcurementRequestor : DbEntityBase
    {
        public Guid ProcurementId { get; set; }

        public Guid? UserId { get; set; }

        public string Email { get; set; }
    }
}

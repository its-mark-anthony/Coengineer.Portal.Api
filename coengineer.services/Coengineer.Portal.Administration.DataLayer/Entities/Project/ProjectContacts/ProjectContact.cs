using System;
using System.ComponentModel.DataAnnotations.Schema;

using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProjectContact : DbEntityBase
    {
        public string Name { get; set; }

        public string Title { get; set; }

        public string Email { get; set; }

        [Column("phone_number_1")]
        public string PhoneNumber1 { get; set; }

        [Column("phone_number_2")]
        public string PhoneNumber2 { get; set; }

        public ProjectContactCategory Category { get; set; }

        public Guid ProjectId { get; set; }
        public virtual Project Project { get; set; }
    }
}

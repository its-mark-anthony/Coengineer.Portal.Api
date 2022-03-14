using NodaTime;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Coengineer.Portal.Core
{
    /// <summary>
    /// The event entity based class that is not included in the auto update
    /// based on logged in user when creating or updating a record
    /// </summary>
    public class DbEventEntityBase
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        public Instant CreatedOn { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }

        public Instant? UpdatedOn { get; set; }

        public Guid? UpdaterId { get; set; }

        public string UpdatedBy { get; set; }
    }
}

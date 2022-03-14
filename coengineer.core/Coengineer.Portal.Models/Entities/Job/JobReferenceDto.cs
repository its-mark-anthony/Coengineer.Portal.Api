using System;

namespace Coengineer.Portal.Models
{
    public class JobReferenceDto
    {
        public Guid? JobId { get; set; }

        public object ReferenceObject { get; set; }
    }
}

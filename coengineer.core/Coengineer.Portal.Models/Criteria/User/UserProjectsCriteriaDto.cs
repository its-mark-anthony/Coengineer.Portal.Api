using System;

namespace Coengineer.Portal.Models
{
    public class UserProjectsCriteriaDto : BaseFilterCriteria
    {
        public Guid? UserId { get; set; }

        public Guid? ProjectId { get; set; }

    }
}

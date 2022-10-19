using System;
using System.ComponentModel.DataAnnotations;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class EntityModuleApprovalPathSaveDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public Guid EntityId { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public EntityType EntityType { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public Guid ApprovalPathId { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public EntityType TargetEntityType { get; set; }
    }
}

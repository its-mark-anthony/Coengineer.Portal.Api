using Coengineer.Portal.Shared;
using System;
using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class ProcurementCreateDto : ProcurementUpdateDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public Guid EntityId { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public EntityType EntityType { get; set; }
    }
}

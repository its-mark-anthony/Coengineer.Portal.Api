using System;
using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class SubsystemCodeDto : EntityBaseDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public Guid SystemId { get; set; }

        public string Code { get; set; }
    }
}

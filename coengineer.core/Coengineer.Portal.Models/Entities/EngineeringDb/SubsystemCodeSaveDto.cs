using System;
using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class SubsystemCodeSaveDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public Guid SystemId { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public string Code { get; set; }
    }
}

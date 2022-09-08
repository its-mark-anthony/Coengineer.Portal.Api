using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class SystemCodeSaveDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public string Code { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class ServiceZoneSaveDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public string Zone { get; set; }
    }
}

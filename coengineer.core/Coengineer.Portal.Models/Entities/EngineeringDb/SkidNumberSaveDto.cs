using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class SkidNumberSaveDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public string Skid { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class JunctionBoxNumberSaveDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public string Junction { get; set; }
    }
}

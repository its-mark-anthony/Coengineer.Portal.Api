using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class EngineeringDbProjectUpdateDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public string Name { get; set; }

        public string Description { get; set; }
    }
}

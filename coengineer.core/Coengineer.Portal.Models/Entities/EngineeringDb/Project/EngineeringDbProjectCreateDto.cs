using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class EngineeringDbProjectCreateDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public string Name { get; set; }

        public string Description { get; set; }
    }
}

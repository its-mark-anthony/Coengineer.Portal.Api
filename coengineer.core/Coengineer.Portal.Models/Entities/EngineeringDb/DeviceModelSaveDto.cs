using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class DeviceModelSaveDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public string Model { get; set; }

        public string Description { get; set; }
    }
}

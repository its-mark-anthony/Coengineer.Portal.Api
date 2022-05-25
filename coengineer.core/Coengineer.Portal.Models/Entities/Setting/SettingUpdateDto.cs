using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class SettingUpdateDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public string Value { get; set; }
    }
}

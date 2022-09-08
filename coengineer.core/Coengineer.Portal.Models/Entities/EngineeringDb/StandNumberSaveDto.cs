using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class StandNumberSaveDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public string Stand { get; set; }
    }
}

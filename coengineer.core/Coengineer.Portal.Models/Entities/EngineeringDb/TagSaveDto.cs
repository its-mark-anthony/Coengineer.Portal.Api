using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class TagSaveDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public string AssetName { get; set; }

        public string AssetDescription { get; set; }
    }
}

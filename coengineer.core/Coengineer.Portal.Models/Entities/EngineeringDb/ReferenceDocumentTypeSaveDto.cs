using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class ReferenceDocumentTypeSaveDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public string Type { get; set; }
    }
}

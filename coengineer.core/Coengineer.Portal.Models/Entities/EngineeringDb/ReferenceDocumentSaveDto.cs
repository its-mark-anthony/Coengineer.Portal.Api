using System;
using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class ReferenceDocumentSaveDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public Guid ReferenceDocumentTypeId { get; set; }


        [Required(ErrorMessage = "Cannot be blank.")]
        public string DocumentNumber { get; set; }
    }
}

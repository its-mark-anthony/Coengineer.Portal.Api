using System;
using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class ReferenceDocumentDto : EntityBaseDto
    {
        public string DocumentNumber { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public Guid ReferenceDocumentTypeId { get; set; }

        public ReferenceDocumentTypeDto ReferenceDocumentType { get; set; }
    }
}

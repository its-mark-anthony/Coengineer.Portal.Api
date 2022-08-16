using System;
using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class DeviceReferenceDocumentSaveDto : EntityBaseDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public Guid DeviceId { get; set; }

        public Guid ReferenceDocumentId { get; set; }

        public Guid ReferenceDocumentTypeId { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public ReferenceDocumentDto ReferenceDocument { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public ReferenceDocumentTypeDto ReferenceDocumentType { get; set; }

        public DeviceDto Device { get; set; }

    }
}

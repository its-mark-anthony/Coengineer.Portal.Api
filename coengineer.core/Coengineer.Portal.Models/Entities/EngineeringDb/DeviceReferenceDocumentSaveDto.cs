using System;
using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class DeviceReferenceDocumentSaveDto : EntityBaseDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public Guid DeviceId { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public Guid ReferenceDocumentId { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public Guid ReferenceDocumentTypeId { get; set; }

        public ReferenceDocumentDto ReferenceDocument { get; set; }

        public ReferenceDocumentTypeDto ReferenceDocumentType { get; set; }

        public DeviceDto Device { get; set; }

    }
}

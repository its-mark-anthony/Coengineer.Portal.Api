using System;
﻿using Coengineer.Portal.Shared;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class VendorSaveDto
    {
        public Guid? Id { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public string SupplierReference { get; set; }

        [Required(ErrorMessage = "Address details is required.")]
        public Address Address { get; set; }

        public IEnumerable<AttachmentRequestDto> Attachments { get; set; }
    }
}

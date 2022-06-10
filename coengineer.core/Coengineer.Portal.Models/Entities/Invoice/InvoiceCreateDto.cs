using Coengineer.Portal.Shared;
using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class InvoiceCreateDto : InvoiceUpdateDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public Guid EntityId { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public EntityType EntityType { get; set; }

        public string OrderReference { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public Instant InvoiceDate { get; set; }

        public IEnumerable<InvoiceLineItemSaveDto> LineItems { get; set; }
    }
}

using Coengineer.Portal.Shared;
using NodaTime;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class ProjectClientPurchaseOrderUpdateDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public string PurchaseOrderNo { get; set; }

        [DefaultValue(null)]
        public string Description { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public Instant OrderDate { get; set; }

        [DefaultValue(null)]
        public Instant? DueDate { get; set; }

        [DefaultValue(null)]
        public decimal? OrderValue { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public ActionStatus Status { get; set; }

        public IEnumerable<AttachmentRequestDto> Attachments { get; set; }
    }
}

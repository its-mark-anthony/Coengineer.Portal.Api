using Coengineer.Portal.Shared;
using NodaTime;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class ProjectClientContractUpdateDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public string ReferenceNo { get; set; }

        [DefaultValue(null)]
        public string Description { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public Instant ContractDate { get; set; }

        [DefaultValue(null)]
        public Instant? CompletionDate { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public ActionStatus Status { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public ContractRetentionType RetentionType { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        [DefaultValue(ConfirmationStatus.No)]
        public ConfirmationStatus LiquidatedDamages { get; set; }

        public IEnumerable<AttachmentRequestDto> Attachments { get; set; }
    }
}

using Coengineer.Portal.Shared;
using NodaTime;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class TimeoffRangeSaveDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public Instant StartDate { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public Instant EndDate { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public TimeoffType Type { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public DayType Range { get; set; }

        public string Comment { get; set; }

        public IEnumerable<AttachmentRequestDto> Attachments { get; set; }
    }
}

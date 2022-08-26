using System;
using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class DeviceIoSaveDto : EntityBaseDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public Guid DeviceId { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public string IoType { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public string IoClassification { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public string IoDescription { get; set; }

        public DeviceDto Device { get; set; }

    }
}

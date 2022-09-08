using System;
using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class DeviceTypeIoSaveDto : EntityBaseDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public Guid DeviceTypeId { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public string IoType { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public string IoClassification { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public string IoDescription { get; set; }

        public DeviceTypeDto DeviceType { get; set; }

    }
}

using Coengineer.Portal.Shared;
using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class DeviceTypeIoPatchDto : IPatchable
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public string IoType { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public string IoClassification { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public string IoDescription { get; set; }
    }
}

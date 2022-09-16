using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class DeviceTypeSaveDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public string Type { get; set; }

        public string Description { get; set; }

        public IEnumerable<DeviceTypeIoDto> DeviceTypeIos { get; set; }
    }
}

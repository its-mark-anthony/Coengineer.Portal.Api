using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class SettingCategoryUpdateDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public IEnumerable<SettingUpdateDto> Settings { get; set; }
    }
}

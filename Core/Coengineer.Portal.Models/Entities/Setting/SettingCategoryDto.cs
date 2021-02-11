using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class SettingCategoryDto : EntityBaseDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public int DisplayOrder { get; set; }

        public IEnumerable<SettingDto> Settings { get; set; }
    }
}

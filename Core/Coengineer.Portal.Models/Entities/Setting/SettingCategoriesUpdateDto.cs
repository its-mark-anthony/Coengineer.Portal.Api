using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class SettingCategoriesUpdateDto
    {
        public IEnumerable<SettingCategoryUpdateDto> SettingCategories { get; set; }
    }
}

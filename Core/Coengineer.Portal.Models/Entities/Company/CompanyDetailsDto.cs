using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class CompanyDetailsDto : CompanyDto
    {
        public IEnumerable<SettingCategoryDto> SettingCategories { get; set; }
    }
}

using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class UserDetailsDto : UserDto
    {
        public CompanyDto Company { get; set; }

        public DepartmentDto Department { get; set; }

        public PositionDto Position { get; set; }

        public IEnumerable<RoleDto> Roles { get; set; }

        public IEnumerable<ProjectDto> Projects { get; set; }

        public IEnumerable<SettingCategoryDto> SettingCategories { get; set; }
    }
}

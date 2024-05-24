using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class CompanySettingThemePatchDto : IPatchable
    {
        public ThemeType? ThemeType { get; set; }
    }
}

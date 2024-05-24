using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class CompanySettingThemePatchDto : IPatchable
    {
        public string InvoiceTemplateColor { get; set; }
        public ThemeType? ThemeType { get; set; }
    }
}

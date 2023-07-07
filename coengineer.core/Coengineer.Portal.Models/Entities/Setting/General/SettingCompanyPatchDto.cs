using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class SettingCompanyPatchDto : IPatchable
    {
        public SettingCompanyRefDto Value { get; set; }
    }
}
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class SettingUserPatchDto : IPatchable
    {
        public SettingUserRefDto Value { get; set; }
    }
}

namespace Coengineer.Portal.Models
{
    public class SettingUserDto : EntityBaseDto
    {
        public string Key { get; set; }

        public SettingUserRefDto Value { get; set; }
    }
}

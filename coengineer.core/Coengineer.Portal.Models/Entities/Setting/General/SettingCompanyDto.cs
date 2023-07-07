namespace Coengineer.Portal.Models
{
    public class SettingCompanyDto : EntityBaseDto
    {
        public string Key { get; set; }

        public SettingCompanyRefDto Value { get; set; }
    }
}

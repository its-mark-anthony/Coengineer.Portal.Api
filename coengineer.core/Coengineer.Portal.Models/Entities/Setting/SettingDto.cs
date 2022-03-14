using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class SettingDto : EntityBaseDto
    {
        public int DisplayOrder { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public DataType Type { get; set; }

        public string Value { get; set; }
    }
}

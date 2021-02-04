using System;

namespace Coengineer.Portal.Models
{
    public class SettingOptionSaveDto
    {
        public Guid Id { get; set; }

        public int DisplayOrder { get; set; }

        public string Value { get; set; }

        public string Text { get; set; }
    }
}

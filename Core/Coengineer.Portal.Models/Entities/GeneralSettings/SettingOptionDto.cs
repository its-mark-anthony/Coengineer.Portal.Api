using System;

namespace Coengineer.Portal.Models
{
    public class SettingOptionDto : EntityBaseDto
    {
        public int DisplayOrder { get; set; }

        public string Value { get; set; }

        public string Text { get; set; }
    }
}

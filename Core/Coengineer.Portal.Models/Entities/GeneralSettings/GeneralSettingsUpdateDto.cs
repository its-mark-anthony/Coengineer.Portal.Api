using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class GeneralSettingsUpdateDto
    {
        public Guid CompanyId { get; set; }

        public int DisplayOrder { get; set; }

        public string Name { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Value { get; set; }

        public DataType Type { get; set; }

        public virtual IEnumerable<SettingOptionSaveDto> SettingOptions { get; set; }
    }
}

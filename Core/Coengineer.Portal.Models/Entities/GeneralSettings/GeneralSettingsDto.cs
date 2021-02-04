using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class GeneralSettingsDto : EntityBaseDto
    {
        public Guid CompanyId { get; set; }

        public int DisplayOrder { get; set; }

        public string Name { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public object Value { get; set; }

        public DataType Type { get; set; }

        public virtual IEnumerable<SettingOptionDto> SettingOptions { get; set; }
    }
}

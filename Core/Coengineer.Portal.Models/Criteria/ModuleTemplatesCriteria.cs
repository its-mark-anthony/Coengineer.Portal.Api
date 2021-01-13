using System;
using System.Collections.Generic;
using System.Text;

namespace Coengineer.Portal.Models
{
    public class ModuleTemplatesCriteria : EntityBaseCriteria
    {
        public bool IncludeModule { get; set; }

        public bool IncludeColumns { get; set; }

        public bool IncludeFilters { get; set; }

        public bool SortTemplates { get; set; }

        public bool SortColumns { get; set; }

        public bool SortFilters { get; set; }
    }
}

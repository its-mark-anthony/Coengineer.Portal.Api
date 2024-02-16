using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProjectRevenueCriteriaDto : BaseFilterCriteria
    {
        public List<Guid> ProjectIds { get; set; }
        public List<MonthlyType> TargetMonths { get; set; }
        public bool? ShowFavoriteProjectsData { get; set; }
    }
}

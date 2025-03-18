using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ProjectRevenueCriteriaDto : BaseFilterCriteria
    {
        public List<Guid> ProjectIds { get; set; }
        public List<MonthlyType> TargetMonths { get; set; }
        public int? Year { get; set; }
        public bool? ShowFavoriteProjectsData { get; set; }
    }
}

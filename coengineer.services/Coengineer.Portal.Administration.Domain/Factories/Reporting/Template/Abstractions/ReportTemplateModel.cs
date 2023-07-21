using System.Collections.Generic;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public class ReportTemplateModel
    {
        private readonly ReportTemplateDto _reportTemplate;

        private readonly List<ReportTemplateFilterGroupDto> _reportTemplateFilterGroups;

        private readonly List<ReportTemplateColumnGroupDto> _reportTemplateColumnGroups;

        public ReportTemplateModel(EntityType entityType, string description)
        {
            _reportTemplateFilterGroups = new List<ReportTemplateFilterGroupDto>();
            _reportTemplateColumnGroups = new List<ReportTemplateColumnGroupDto>();
            _reportTemplate = new ReportTemplateDto()
            {
                EntityType = entityType,
                Description = description,
                ReportTemplateFilterGroups = _reportTemplateFilterGroups,
                ReportTemplateColumnGroups = _reportTemplateColumnGroups
            };
        }

        public void AddFilterGroup(ReportTemplateFilterGroupDto filterGroup)
        {
            _reportTemplateFilterGroups.Add(filterGroup);
        }

        public void AddColumnGroup(ReportTemplateColumnGroupDto columnGroup)
        {
            _reportTemplateColumnGroups.Add(columnGroup);
        }

        public ReportTemplateDto GetReportTemplate()
        {
            return _reportTemplate;
        }
    }
}

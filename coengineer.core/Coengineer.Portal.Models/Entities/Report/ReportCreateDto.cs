using System.Collections.Generic;
using Coengineer.Portal.Shared;
using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ReportCreateDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public EntityType EntityType { get; set; }

        [PropertyObject]
        public ICollection<ReportFilterSaveDto> ReportFilters { get; set; }

        [PropertyObject]
        public ICollection<ReportColumnSaveDto> ReportColumns { get; set; }

        [PropertyObject]
        public ICollection<ReportRowGroupSaveDto> ReportRowGroups { get; set; }
    }

    public class ReportCreateDtoValidator : AbstractValidator<ReportCreateDto>
    {
        public ReportCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.EntityType).NotEmpty();
        }
    }
}

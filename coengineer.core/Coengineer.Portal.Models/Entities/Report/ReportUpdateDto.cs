using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ReportUpdateDto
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

    public class ReportUpdateDtoValidator : AbstractValidator<ReportUpdateDto>
    {
        public ReportUpdateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.EntityType).NotEmpty();
        }
    }
}

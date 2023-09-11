using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IReportRowGroupCreateCommand :
        IDbCommand2<ReportRowGroupCreateCommandModel, IdsResponseDto>
    { }

    public class ReportRowGroupCreateCommand :
        DbCommandBase2<ReportRowGroupCreateCommandModel, IdsResponseDto>,
        IReportRowGroupCreateCommand
    {
        private Report _report;

        public ReportRowGroupCreateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var context = (DbContext as AdministrationDbContext);
            var rowGroups = _cmd.ReportRowGroups.Select(rowGroup => new ReportRowGroup
            {
                ReportId = _cmd.ReportId,
                DisplayOrder = rowGroup.DisplayOrder,
                ReportColumnId = _report.ReportColumns
                    .FirstOrDefault(column => column.FieldName == rowGroup.ReportColumnFieldName)
                    .Id
            });

            await DbContext.AddRangeAsync(rowGroups);

            _result.Ids = rowGroups
                .Select(rowGroup => rowGroup.Id)
                .ToList();
        }

        protected override bool ValidateModel()
        {
            var context = DbContext as AdministrationDbContext;

            _report = context.Reports
                .Include(r => r.ReportFilters)
                .Include(r => r.ReportColumns)
                .Include(r => r.ReportRowGroups)
                .FirstOrDefault(r => r.Id == _cmd.ReportId);

            return _report != null && _cmd.ReportId != Guid.Empty;
        }
    }

    public class ReportRowGroupCreateCommandModel
    {
        public Guid ReportId { get; set; }

        public ICollection<ReportRowGroupSaveDto> ReportRowGroups { get; set; }
    }
}

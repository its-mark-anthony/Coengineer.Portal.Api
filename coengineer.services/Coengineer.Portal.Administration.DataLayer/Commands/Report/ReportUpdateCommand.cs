using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IReportUpdateCommand :
        IDbCommand2<ReportUpdateCommandModel, IdResponseDto>
    { }

    public class ReportUpdateCommand :
        DbCommandBase2<ReportUpdateCommandModel, IdResponseDto>,
        IReportUpdateCommand
    {
        private Report _report;

        public ReportUpdateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var context = (DbContext as AdministrationDbContext);

            // Remove previous filters, rowGroups and columns
            await Task.Run(() =>
            {
                context.RemoveRange(_report.ReportFilters);
                context.RemoveRange(_report.ReportRowGroups);
                context.RemoveRange(_report.ReportColumns);
            });

            _report.ReportFilters = _cmd.ReportFilters.Select(filter => new ReportFilter
            {
                DisplayOrder = filter.DisplayOrder,
                FieldName = filter.FieldName,
                DisplayName = filter.DisplayName,
                DataType = filter.DataType,
            }).ToArray();

            _report.ReportColumns = _cmd.ReportColumns.Select(column => new ReportColumn
            {
                DisplayOrder = column.DisplayOrder,
                FieldName = column.FieldName,
                DisplayName = column.DisplayName,
                DataType = column.DataType,
                DataOperator = column.DataOperator ?? DataOperator.None
            }).ToArray();

            _report.ReportRowGroups = null;

            await Task.Run(() =>
            {
                context.UpdateRange(_report);
            });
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

    public class ReportUpdateCommandModel
    {
        public Guid ReportId { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }
        public EntityType EntityType { get; set; }
        public ICollection<ReportFilterSaveDto> ReportFilters { get; set; }
        public ICollection<ReportColumnSaveDto> ReportColumns { get; set; }
    }
}

using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IReportCreateCommand :
        IDbCommand2<ReportCreateCommandModel, IdResponseDto>
    { }

    public class ReportCreateCommand :
        DbCommandBase2<ReportCreateCommandModel, IdResponseDto>,
        IReportCreateCommand
    {

        public ReportCreateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var context = (DbContext as AdministrationDbContext);

            var createEntityRef = new Report
            {
                Name = _cmd.Name,
                Description = _cmd.Description,
                EntityType = _cmd.EntityType,
            };

            var filters = _cmd.ReportFilters.Select(filter => new ReportFilter
            {
                DisplayOrder = filter.DisplayOrder,
                FieldName = filter.FieldName,
                DisplayName = filter.DisplayName,
                DataType = filter.DataType,
            });

            if (filters.Any())
                createEntityRef.ReportFilters = filters.ToArray();

            var columns = _cmd.ReportColumns.Select(column => new ReportColumn
            {
                DisplayOrder = column.DisplayOrder,
                FieldName = column.FieldName,
                DisplayName = column.DisplayName,
                DataType = column.DataType,
                DataOperator = column.DataOperator ?? DataOperator.None
            });

            if (columns.Any())
                createEntityRef.ReportColumns = columns.ToArray();

            await DbContext.AddAsync(createEntityRef);

            _result.Id = createEntityRef.Id;
        }

        protected override bool ValidateModel()
        {
            return true;
        }
    }

    public class ReportCreateCommandModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public EntityType EntityType { get; set; }

        public ICollection<ReportFilterSaveDto> ReportFilters { get; set; }
        public ICollection<ReportColumnSaveDto> ReportColumns { get; set; }
    }
}

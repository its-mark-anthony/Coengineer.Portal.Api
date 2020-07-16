using System;
using System.Threading.Tasks;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IReportColumnsService
        : IEntityServiceBase<AdministrationDbContext,
            ReportColumn,
            ReportColumnDto,
            ReportColumnDto,
            ReportColumnSaveDto,
            ReportColumnSaveDto>
    {
    }
}

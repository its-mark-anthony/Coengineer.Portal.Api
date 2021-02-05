using System.Threading.Tasks;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IReportsService
        : IEntityServiceBase<AdministrationDbContext,
            Report,
            ReportDto,
            ReportDetailsDto,
            ReportCreateDto,
            ReportUpdateDto,
            ReportsCriteria>
    {
        Task<ServiceCollectionResponse<ModuleTemplateDto>> GetModuleTemplatesAsync(
            DbRequest<ModuleTemplatesCriteria> request);
    }
}

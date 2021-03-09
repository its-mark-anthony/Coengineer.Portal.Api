using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IReportsService : IEntityServiceBase
    {
        Task<ServiceEntityResponse<ReportDetailsDto>> GetEntityAsync(Guid id);
        
        Task<ServiceCollectionResponse<ReportDto>> GetEntitiesAsync(
            DbRequest<ReportsCriteria> request);

        Task<ServiceEntityResponse<ReportDetailsDto>> CreateEntityAsync(
            ReportCreateDto payload);

        Task<ServiceEntityResponse<ReportDetailsDto>> UpdateEntityAsync(
            Guid id,
            ReportUpdateDto payload);

        Task<ServiceEntityResponse<ReportDetailsDto>> DeleteEntityAsync(Guid id);

        Task<ServiceCollectionResponse<ModuleTemplateDto>> GetModuleTemplatesAsync(
            DbRequest<ModuleTemplatesCriteria> request);
    }
}

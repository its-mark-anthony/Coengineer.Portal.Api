using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration
{
    public interface IReportsService : IEntityServiceBase
    {
        Task<Response<ReportDetailsDto>> GetEntityAsync(Guid id);
        
        Task<Response<List<ReportDto>>> GetEntitiesAsync(
            Request<ReportsCriteria> request);

        Task<Response<ReportDetailsDto>> CreateEntityAsync(
            ReportCreateDto payload);

        Task<Response<ReportDetailsDto>> UpdateEntityAsync(
            Guid id,
            ReportUpdateDto payload);

        Task<Response<ReportDetailsDto>> DeleteEntityAsync(Guid id);

        Task<Response<List<ModuleTemplateDto>>> GetModuleTemplatesAsync(
            Request<ModuleTemplatesCriteria> request);
    }
}

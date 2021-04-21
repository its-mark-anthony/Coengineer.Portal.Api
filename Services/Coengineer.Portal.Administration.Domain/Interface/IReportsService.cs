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
        Task<Response<ReportDetailsDto>> GetReportAsync(Guid id);
        
        Task<Response<List<ReportDto>>> GetReportsAsync(
            Request<ReportsCriteria> request);

        Task<Response<ReportDetailsDto>> CreateReportAsync(
            ReportCreateDto payload);

        Task<Response<ReportDetailsDto>> UpdateReportAsync(
            Guid id,
            ReportUpdateDto payload);

        Task<Response<ReportDetailsDto>> DeleteReportAsync(Guid id);

        Task<Response<List<ModuleTemplateDto>>> GetModuleTemplatesAsync(
            Request<ModuleTemplatesCriteria> request);
    }
}

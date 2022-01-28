using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiProcurementService : IApiClientBase
    {
        // Approval Paths
        Task<Response<List<ProcurementSummaryDto>>> GetAllProcurementAsync(ProcurementsCriteriaDto criteria);

        Task<Response<ProcurementDto>> GetProcurementAsync(Guid id);

        Task<Response<ProcurementDto>> CreateProcurementAsync(ProcurementCreateDto payload);

        Task<Response<ProcurementDto>> UpdateProcurementAsync(Guid id, ProcurementUpdateDto payload);

    }
}

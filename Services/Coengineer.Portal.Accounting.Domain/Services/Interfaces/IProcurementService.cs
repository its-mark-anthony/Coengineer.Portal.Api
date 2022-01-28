using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;


namespace Coengineer.Portal.Accounting.Domain
{
    public interface IProcurementService : IEntityServiceBase
    {
        Task<Response<List<ProcurementDto>>> GetProcurementsAsync(Request<ProcurementsCriteria> request);

        Task<Response<ProcurementDto>> GetProcurementAsync(Guid id);

        Task<Response<ProcurementDto>> CreateProcurementAsync(ProcurementCreateDto payload);

        Task<Response<ProcurementDto>> UpdateProcurementAsync(Guid id, ProcurementUpdateDto payload);
    }
}

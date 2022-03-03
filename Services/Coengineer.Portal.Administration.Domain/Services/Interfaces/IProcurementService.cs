using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IProcurementService : IEntityServiceBase
    {
        Task<Response<List<ProcurementDto>>> GetProcurementsAsync(Request<ProcurementsCriteria> request);

        Task<Response<ProcurementDto>> GetProcurementAsync(Guid id);

        Task<Response<ProcurementDto>> CreateProcurementAsync(ProcurementCreate payload);

        Task<Response<ProcurementDto>> UpdateProcurementAsync(
            Guid id,
            ProcurementUpdateDto payload);

        Task<Response<ProcurementDto>> CloneProcurementAsync(
            Guid id,
            ProcurementCloneDto payload);

        Task<Response<List<ProcurementItemDto>>> GetProcurementItemsAsync(Guid procurementId);

        Task<Response<ProcurementItemDto>> GetProcurementItemAsync(
            Guid procurementId,
            Guid itemId);

        Task<Response<ProcurementItemDto>> CreateProcurementItemAsync(
            Guid procurementId,
            ProcurementItemCreateDto payload);

        Task<Response<List<ProcurementItemDto>>> CreateProcurementItemAsync(
            Guid procurementId,
            List<ProcurementItemCreateDto> payload);

        Task<Response<ProcurementItemDto>> UpdateProcurementItemAsync(
            Guid procurementId,
            Guid itemId,
            ProcurementItemUpdateDto payload);

        Task<Response<ProcurementItemDto>> DeleteProcurementItemAsync(Guid id);
    }
}

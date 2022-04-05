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
        Task<Response<List<ProcurementSummaryDto>>> GetProcurementsAsync(ProcurementsCriteriaDto criteria);

        Task<Response<ProcurementDto>> GetProcurementAsync(Guid id);

        Task<Response<IdResponseDto>> CreateProcurementAsync(ProcurementCreateDto payload);

        Task<Response<IdResponseDto>> UpdateProcurementAsync(
            Guid id,
            ProcurementUpdateDto payload);

        Task<Response<IdResponseDto>> CloneProcurementAsync(
            Guid id);

        Task<Response<List<ProcurementItemDto>>> GetProcurementItemsAsync(Guid procurementId);

        Task<Response<ProcurementItemDto>> GetProcurementItemAsync(
            Guid procurementId,
            Guid itemId);

        Task<Response<IdResponseDto>> CreateProcurementItemAsync(
            Guid procurementId,
            ProcurementItemSaveDto payload);

        Task<Response<IdResponseDto>> UpdateProcurementItemAsync(
            Guid procurementId,
            Guid itemId,
            ProcurementItemSaveDto payload);

        Task<Response<bool>> DeleteProcurementItemAsync(Guid id);
    }
}

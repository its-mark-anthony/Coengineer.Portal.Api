using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiProcurementService : IApiClientBase
    {
        Task<Response<List<ProcurementSummaryDto>>> GetProcurementsAsync(ProcurementsCriteriaDto criteria);

        Task<Response<ProcurementDto>> GetProcurementAsync(Guid id);

        Task<Response<ProcurementDto>> CreateProcurementAsync(ProcurementCreateDto payload);

        Task<Response<ProcurementDto>> UpdateProcurementAsync(
            Guid id,
            ProcurementUpdateDto payload);

        Task<Response<ProcurementDto>> CloneProcurementAsync(Guid id);

        Task<Response<List<ProcurementItemDto>>> GetProcurementItemsAsync(Guid procurementId);

        Task<Response<ProcurementItemDto>> GetProcurementItemAsync(
            Guid procurementId,
            Guid itemId);

        Task<Response<ProcurementItemDto>> CreateProcurementItemAsync(
            Guid procurementId,
            ProcurementItemCreateDto payload);

        Task<Response<ProcurementItemDto>> UpdateProcurementItemAsync(
            Guid procurementId,
            Guid itemId,
            ProcurementItemUpdateDto payload);

        Task<Response<ProcurementItemDto>> DeleteProcurementItemAsync(
            Guid procurementId,
            Guid itemId);
    }
}

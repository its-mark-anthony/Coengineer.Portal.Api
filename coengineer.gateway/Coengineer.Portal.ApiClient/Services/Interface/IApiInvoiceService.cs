using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiInvoiceService : IApiClientBase
    {
        Task<Response<List<InvoiceSummaryDto>>> GetInvoicesAsync(
            InvoicesCriteriaDto criteria);

        Task<Response<InvoiceDto>> GetInvoiceAsync(Guid id);
        
        Task<Response<IdResponseDto>> CreateInvoiceAsync(InvoiceCreateDto payload);

        Task<Response<IdResponseDto>> UpdateInvoiceAsync(
            Guid id,
            InvoiceUpdateDto payload);
    }
}

using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public class InvoiceService
        : EntityServiceBase<AdministrationDbContext>, IInvoiceService
    {
        private readonly IInvoiceQuery _invoiceQuery;
        private readonly IInvoiceSummaryQuery _summaryQuery;

        public InvoiceService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<InvoiceService> logger,

            IInvoiceQuery invoiceQuery,
            IInvoiceSummaryQuery summaryQuery)
            : base(context, context.UserContext, mapper, logger)
        {
            _invoiceQuery = invoiceQuery;
            _summaryQuery = summaryQuery;
        }

        public async Task<Response<List<InvoiceSummaryDto>>> GetInvoicesAsync(
            InvoicesCriteriaDto criteria)
        {
            try
            {
                var listingCriteria = Mapper.Map<InvoiceSummaryCriteria>(criteria);
                var summary = await Task.Run(() => _summaryQuery
                    .GetQuery(listingCriteria).ToList());
                var totalCount = _summaryQuery.GetTotalCount();

                return Response<List<InvoiceSummaryDto>>.Success(summary, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<InvoiceSummaryDto>>.BadRequestError(
                    $"Error while retrieving invoices.");
            }
        }

        public async Task<Response<InvoiceDto>> GetInvoiceAsync(Guid id)
        {
            try
            {
                var invoice = await Task.Run(() => _invoiceQuery
                    .GetQuery(new BaseCriteria() { Id = id }).FirstOrDefault());

                return Response<InvoiceDto>.Success(invoice);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<InvoiceDto>.BadRequestError(
                    $"Error while retrieving invoice with id {id}.");
            }
        }

    }
}

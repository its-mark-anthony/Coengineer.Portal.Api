using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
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

        private readonly IInvoiceCreateCommand _createCommand;
        private readonly IInvoiceUpdateCommand _updateCommand;

        public InvoiceService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<InvoiceService> logger,

            IInvoiceQuery invoiceQuery,
            IInvoiceSummaryQuery summaryQuery,

            IInvoiceCreateCommand createCommand,
            IInvoiceUpdateCommand updateCommand)
            : base(context, context.UserContext, mapper, logger)
        {
            _invoiceQuery = invoiceQuery;
            _summaryQuery = summaryQuery;

            _createCommand = createCommand;
            _updateCommand = updateCommand;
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

        public async Task<Response<IdResponseDto>> CreateInvoiceAsync(InvoiceCreateDto createPayload)
        {
            try
            {
                var validationErrors = ValidateProperties(createPayload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<InvoiceCreateCommandModel>(createPayload);
                await _createCommand.ExecuteAsync(commandModel);

                var entityResult = _createCommand.GetResult();
                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating invoice.");
            }
        }

        
        public async Task<Response<IdResponseDto>> UpdateInvoiceAsync(Guid id,
            InvoiceUpdateDto updatePayload)
        {
            try
            {
                var validationErrors = ValidateProperties(updatePayload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<InvoiceUpdateCommandModel>(updatePayload);
                commandModel.InvoiceId = id;
                await _updateCommand.ExecuteAsync(commandModel);

                var entityResult = _updateCommand.GetResult();
                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating invoice with id {id}.");
            }
        }
    }
}

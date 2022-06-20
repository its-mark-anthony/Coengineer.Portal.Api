using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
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
        private readonly IInvoiceLineItemQuery _lineItemQuery;

        private readonly IInvoiceCreateCommand _createCommand;
        private readonly IInvoiceUpdateCommand _updateCommand;
        private readonly IInvoiceLineItemCreateCommand _lineItemCreateCommand;
        private readonly IInvoiceLineItemUpdateCommand _lineItemUpdateCommand;
        private readonly IInvoiceLineItemDeleteCommand _lineItemDeleteCommand;

        public InvoiceService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<InvoiceService> logger,

            IInvoiceQuery invoiceQuery,
            IInvoiceSummaryQuery summaryQuery,
            IInvoiceLineItemQuery lineItemQuery,

            IInvoiceCreateCommand createCommand,
            IInvoiceUpdateCommand updateCommand,
            IInvoiceLineItemCreateCommand lineItemCreateCommand,
            IInvoiceLineItemUpdateCommand lineItemUpdateCommand,
            IInvoiceLineItemDeleteCommand lineItemDeleteCommand)
            : base(context, context.UserContext, mapper, logger)
        {
            _invoiceQuery = invoiceQuery;
            _summaryQuery = summaryQuery;
            _lineItemQuery = lineItemQuery;

            _createCommand = createCommand;
            _updateCommand = updateCommand;
            _lineItemCreateCommand = lineItemCreateCommand;
            _lineItemUpdateCommand = lineItemUpdateCommand;
            _lineItemDeleteCommand = lineItemDeleteCommand;
        }

        public async Task<Response<List<InvoiceSummaryDto>>> GetInvoicesAsync(
            InvoicesCriteriaDto criteria)
        {
            try
            {
                var listingCriteria = Mapper.Map<InvoiceSummaryCriteria>(criteria);
                var summary = await _summaryQuery
                    .GetQuery(listingCriteria)
                    .ToListAsync();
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

        public async Task<Response<List<InvoiceLineItemDto>>> GetInvoiceLineItemsAsync(Guid invoiceId)
        {
            try
            {
                var invoiceLineItems = await _lineItemQuery
                    .GetQuery(new InvoiceItemListCriteria() { InvoiceId = invoiceId })
                    .ToListAsync();
                var totalCount = _lineItemQuery.GetTotalCount();

                return Response<List<InvoiceLineItemDto>>.Success(invoiceLineItems, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<InvoiceLineItemDto>>.BadRequestError(
                    $"Error while retrieving invoice line items.");
            }
        }

        public async Task<Response<InvoiceLineItemDto>> GetInvoiceLineItemAsync(
            Guid invoiceId,
            Guid lineItemId)
        {
            try
            {
                var criteria = new InvoiceItemListCriteria { Id = lineItemId, InvoiceId = invoiceId };
                var invoiceLineItem = await Task.Run(() => _lineItemQuery
                    .GetQuery(criteria).FirstOrDefault());

                return Response<InvoiceLineItemDto>.Success(invoiceLineItem);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<InvoiceLineItemDto>.BadRequestError(
                    $"Error while updating invoice line item with id: {lineItemId}.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateInvoiceLineItemAsync(
            Guid invoiceId,
            InvoiceLineItemSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<InvoiceLineItemCreateCommandModel>(payload);
                commandModel.InvoiceId = invoiceId;

                await _lineItemCreateCommand.ExecuteAsync(commandModel);

                var entityResult = _lineItemCreateCommand.GetResult();
                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating invoice line item.");
            }
        }

        public async Task<Response<IdResponseDto>> UpdateInvoiceLineItemAsync(
            Guid invoiceId,
            Guid lineItemId,
            InvoiceLineItemSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<InvoiceLineItemUpdateCommandModel>(payload);
                commandModel.InvoiceId = invoiceId;
                commandModel.InvoiceLineItemId = lineItemId;

                await _lineItemUpdateCommand.ExecuteAsync(commandModel);

                var entityResult = _lineItemUpdateCommand.GetResult();
                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating invoice line item with id {lineItemId}.");
            }
        }

        public async Task<Response<bool>> DeleteInvoiceLineItemAsync(Guid id)
        {
            try
            {
                var commandModel = new InvoiceLineItemDeleteCommandModel() { InvoiceLineItemId = id };
                await _lineItemDeleteCommand.ExecuteAsync(commandModel);

                return Response<bool>.Success(true);
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.Message);
                return Response<bool>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<bool>.BadRequestError(
                    $"Error while deleting invoice line item with id: {id}.");
            }
        }
    }
}

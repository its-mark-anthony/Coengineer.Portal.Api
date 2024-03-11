using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public class DeliveryService(
        AdministrationDbContext context,
        IMapper mapper,
        ILogger<DeliveryService> logger,

        IDeliveryQuery deliveryQuery,

        IDeliveryCreateCommand createCommand)
        : EntityServiceBase<AdministrationDbContext>(context, context.UserContext, mapper, logger), IDeliveryService
    {
        private readonly IDeliveryQuery deliveryQuery = deliveryQuery;
        private readonly IDeliveryCreateCommand createCommand = createCommand;

        public async Task<Response<List<DeliveryDto>>> GetDeliveriesAsync(DeliveryCriteriaDto criteria)
        {
            try
            {
                var listingCriteria = Mapper.Map<DeliveryQueryCriteria>(criteria);
                var deliveries = await deliveryQuery
                    .GetQuery(listingCriteria)
                    .ToListAsync();
                var totalCount = deliveryQuery.GetTotalCount();

                return Response<List<DeliveryDto>>.Success(deliveries, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error while retrieving delivery contacts.");
                return Response<List<DeliveryDto>>.BadRequestError(
                    $"Error while retrieving delivery contacts..");
            }
        }

        public async Task<Response<DeliveryDto>> GetDeliveryAsync(Guid id)
        {
            try
            {
                var delivery = await deliveryQuery
                    .GetQuery(new DeliveryQueryCriteria() { Id = id })
                    .FirstOrDefaultAsync();
                if (delivery == null)
                {
                    return Response<DeliveryDto>.NotFoundError($"Delivery Contact with id {id} does not exist.");
                }

                return Response<DeliveryDto>.Success(delivery);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error while retrieving delivery contact with id {id}.", id);
                return Response<DeliveryDto>.BadRequestError(
                    $"Error while retrieving delivery contact with id {id}.");
            }
        }

        public async Task<Response<IdResponseDto>> PatchDeliveryAsync(Guid id, DeliveryPatchDto patch)
        {
            try
            {
                var validationErrors = ValidateProperties(patch);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                return await ApplyPatchAsync<Delivery>(id, patch);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while patching delivery contact with id: {id}.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateDeliveryAsync(DeliveryCreateDto payload)
        {
            try
            {
                var commandModel = Mapper.Map<DeliveryCreateCommandModel>(payload);
                await createCommand.ExecuteAsync(commandModel);

                var entityResult = createCommand.GetResult();

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error while creating delivery contact.");
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating delivery contact.");
            }
        }
    }
}

using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public class ClientService
        : EntityServiceBase<AdministrationDbContext>, IClientService
    {
        private readonly IClientQuery clientQuery;
        private readonly IClientCreateCommand createCommand;
        private readonly IClientUpdateCommand updateCommand;
        private readonly IClientDeleteCommand deleteCommand;

        public ClientService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<ClientService> logger,

            IClientCreateCommand createCommand,
            IClientUpdateCommand updateCommand,
            IClientDeleteCommand deleteCommand,

            IClientQuery clientQuery)
            : base(context, context.UserContext, mapper, logger)
        {
            this.createCommand = createCommand;
            this.updateCommand = updateCommand;
            this.deleteCommand = deleteCommand;

            this.clientQuery = clientQuery;
        }

        public async Task<Response<List<ClientDto>>> GetClientsAsync(ClientsCriteriaDto criteria)
        {
            try
            {
                var queryCriteria = Mapper.Map<ClientQueryCriteria>(criteria);
                var clients = await clientQuery
                    .GetQuery(queryCriteria)
                    .ToListAsync();
                var totalCount = clientQuery.GetTotalCount();

                return Response<List<ClientDto>>.Success(clients, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error while retrieving clients.");
                return Response<List<ClientDto>>.BadRequestError(
                    $"Error while retrieving clients.");
            }
        }

        public async Task<Response<ClientDto>> GetClientAsync(Guid id)
        {
            try
            {
                var vendor = await clientQuery
                    .GetQuery(new ClientQueryCriteria() { Id = id, ShowAllByTenant = true })
                    .FirstOrDefaultAsync();
                if (vendor == null)
                {
                    return Response<ClientDto>.NotFoundError($"Client with id {id} does not exist.");
                }

                return Response<ClientDto>.Success(vendor);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error while retrieving client with id {id}.", id);
                return Response<ClientDto>.BadRequestError(
                    $"Error while retrieving client with id {id}.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateClientAsync(ClientCreateDto createPayload)
        {
            try
            {
                var commandModel = Mapper.Map<ClientCreateCommandModel>(createPayload);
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
                Logger.LogError(ex, $"Error while creating client.");
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating client.");
            }
        }

        public async Task<Response<IdResponseDto>> UpdateClientAsync(Guid id, ClientUpdateDto updatePayload)
        {
            try
            {
                var commandModel = Mapper.Map<ClientUpdateCommandModel>(updatePayload);
                commandModel.ClientId = id;
                await updateCommand.ExecuteAsync(commandModel);

                var entityResult = updateCommand.GetResult();

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error while updating client.");
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating client.");
            }
        }

        public async Task<Response<IdResponseDto>> DeleteClientAsync(Guid id)
        {
            try
            {
                await deleteCommand.ExecuteAsync(new ClientDeleteCommandModel { ClientId = id});

                var entityResult = deleteCommand.GetResult();

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = id });
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error while deleting client witd id: {id}.");
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while deleting client.");
            }
        }
    }
}

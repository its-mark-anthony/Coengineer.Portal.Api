using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IClientService : IEntityServiceBase
    {
        Task<Response<List<ClientDto>>> GetClientsAsync(ClientsCriteriaDto criteria);
        Task<Response<ClientDto>> GetClientAsync(Guid id);
        Task<Response<IdResponseDto>> CreateClientAsync(ClientCreateDto createPayload);
        Task<Response<IdResponseDto>> UpdateClientAsync(Guid id, ClientUpdateDto updatePayload);
        Task<Response<IdResponseDto>> DeleteClientAsync(Guid id);
    }
}

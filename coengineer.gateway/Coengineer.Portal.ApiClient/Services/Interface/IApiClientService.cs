using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiClientService : IApiClientBase
    {
        Task<Response<List<ClientDto>>> GetClientsAsync(ClientsCriteriaDto criteria);
        Task<Response<ClientDto>> GetClientAsync(Guid id);
        Task<Response<IdResponseDto>> CreateClientAsync(ClientCreateDto payload);
        Task<Response<IdResponseDto>> UpdateClientAsync(Guid id, ClientUpdateDto payload);
        Task<Response<IdResponseDto>> DeleteClientAsync(Guid id);
    }
}

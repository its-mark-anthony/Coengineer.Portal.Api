using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.User.Service
{
    public interface IApprovalMappingService : IEntityService
    {
        Task<ServiceCollectionResponse<ApprovalMappingDto>> GetAllApprovalMappingsAsync();

        Task<ServiceCollectionResponse<ApprovalMappingDto>> SearchApprovalMappingsAsync(DbRequest request);

        Task<ServiceEntityResponse<ApprovalMappingDetailsDto>> GetApprovalMappingAsync(Guid id);

        Task<ServiceEntityResponse<ApprovalMappingDto>> CreateApprovalMappingAsync(ApprovalMappingCreateDto createEntity);

        Task<ServiceEntityResponse<ApprovalMappingDto>> UpdateApprovalMappingAsync(Guid id, ApprovalMappingUpdateDto updateEntity);

        Task<ServiceEntityResponse<ApprovalMappingDto>> DeleteApprovalMappingAsync(Guid id);
    }
}

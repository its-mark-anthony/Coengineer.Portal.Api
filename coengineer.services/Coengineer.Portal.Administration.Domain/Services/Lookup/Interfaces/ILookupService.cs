using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface ILookupService : IEntityServiceBase
    {
        Task<Response<List<ApprovalPathDto>>> GetApprovalPathsAsync();

        Task<Response<List<ClientDto>>> GetClientsAsync();

        Task<Response<List<ProjectClientContractDto>>> GetContractsAsync(Guid projectId);

        Task<Response<List<DepartmentDto>>> GetDepartmentAsync();

        Task<Response<List<PositionDto>>> GetPositionsAsync();

        Task<Response<List<ProjectBudgetDto>>> GetProjectBudgetsAsync(Guid projectId);

        Task<Response<List<ProjectDto>>> GetProjectsAsync();

        Task<Response<List<ProjectClientPurchaseOrderDto>>> GetPurchaseOrdersAsync(Guid projectId);

        Task<Response<List<ProjectTaskDto>>> GetProjectTasksAsync(Guid projectId);

        Task<Response<List<UserDto>>> GetUsersAsync();

        Task<Response<List<ContactDto>>> GetContactsAsync(ContactCriteriaDto criteria);

        Task<Response<List<VendorDto>>> GetVendorsAsync(VendorCriteriaDto criteria);

        Task<Response<List<ProjectDto>>> GetCompanyProjectsAsync(Guid companyId);

        Task<Response<List<CurrencyDto>>> GetCurrenciesAsync();

        Task<Response<List<DeliveryDto>>> GetDeliveriesAsync(DeliveryCriteriaDto criteria);
    }
}

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Idp.Models;
using Coengineer.Portal.Idp.Shared;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Idp.Domain
{
    public interface ICompanyService : IEntityServiceBase, IRootService
    {
        Task<Response<List<AuthCompanyDto>>> GetActiveCompaniesAsync();

        Task<Response<List<AuthCompanyDto>>> GetCompaniesAsync(AuthCompanyFilterDto filter);

        Task<Response<LoginDto>> SwitchToCompanyAsync(Guid id);
    }
}

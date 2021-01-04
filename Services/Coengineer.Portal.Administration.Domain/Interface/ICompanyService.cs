using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface ICompanyService
        : IEntityServiceBase<AdministrationDbContext,
            Company,
            CompanyDto,
            CompanyDto,
            CompanyCreateDto,
            CompanyUpdateDto,
            CompaniesCriteria>
    {
    }
}

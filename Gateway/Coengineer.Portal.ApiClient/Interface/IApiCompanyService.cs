using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiCompanyService
        : IApiClientFactoryBase<
            CompanyDto,
            CompanyDto,
            CompanyCreateDto, 
            CompanyUpdateDto,
            CompaniesCriteria>
    {
    }
}

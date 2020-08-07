using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiCompanyService
        : IApiClientFactoryBase<
            CompanyDto,
            CompanyDetailsDto,
            CompanyCreateDto, 
            CompanyUpdateDto>
    {
    }
}

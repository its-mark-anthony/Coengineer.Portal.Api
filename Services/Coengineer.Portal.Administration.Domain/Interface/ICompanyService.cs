using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface ICompanyService : IEntityServiceBase
    {
        Task<ServiceEntityResponse<CompanyDetailsDto>> GetEntityAsync(Guid id);

        Task<ServiceCollectionResponse<CompanyDto>> GetEntitiesAsync(
            DbRequest<CompaniesCriteria> request);

        Task<ServiceCollectionResponse<HolidayDto>> GetHolidaysAsync(Guid id);

        Task<ServiceCollectionResponse<SettingCategoryDto>> GetCompanySettingsAsync(
            Guid id,
            DbRequest<CompanySettingsCriteria> request);

        Task<ServiceCollectionResponse<SettingCategoryDto>> UpdateCompanySettingsAsync(
            Guid id,
            SettingCategoriesUpdateDto payload);
    }
}

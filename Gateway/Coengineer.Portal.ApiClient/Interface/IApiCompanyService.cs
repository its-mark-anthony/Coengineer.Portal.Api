using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiCompanyService
        : IApiClientFactoryBase<
            CompanyDto,
            CompanyDetailsDto,
            CompanyCreateDto, 
            CompanyUpdateDto,
            CompaniesCriteria>
    {
        Task<ServiceCollectionResponse<HolidayDto>> GetHolidaysAsync(Guid id);

        Task<ServiceCollectionResponse<SettingCategoryDto>> SearchSettingsAsync(
            Guid id,
            CompanySettingsCriteria criteria,
            Paging paging);

        Task<ServiceCollectionResponse<SettingCategoryDto>> UpdateSettingsAsync(
            Guid id,
            SettingCategoriesUpdateDto payload);
    }
}

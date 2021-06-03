using System;
using System.Collections.Generic;
using System.Threading.Tasks;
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
        Task<Response<List<HolidayDto>>> GetHolidaysAsync(Guid id);

        Task<Response<List<SettingCategoryDto>>> SearchSettingsAsync(
            Guid id,
            CompanySettingsCriteria criteria);

        Task<Response<List<SettingCategoryDto>>> UpdateSettingsAsync(
            Guid id,
            SettingCategoriesUpdateDto payload);
    }
}

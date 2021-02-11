using System;
using System.Threading.Tasks;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface ICompanyService
        : IEntityServiceBase<AdministrationDbContext,
            Company,
            CompanyDto,
            CompanyDetailsDto,
            CompanyCreateDto,
            CompanyUpdateDto,
            CompaniesCriteria>
    {
        Task<ServiceCollectionResponse<HolidayDto>> GetHolidaysAsync(Guid id);

        Task<ServiceCollectionResponse<SettingCategoryDto>> GetCompanySettingsAsync(
            Guid id,
            DbRequest<CompanySettingsCriteria> request);

        Task<ServiceCollectionResponse<SettingCategoryDto>> UpdateCompanySettingsAsync(
            Guid id,
            SettingCategoriesUpdateDto payload);
    }
}

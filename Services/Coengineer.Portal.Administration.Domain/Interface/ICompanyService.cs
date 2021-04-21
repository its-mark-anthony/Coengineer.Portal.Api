using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration
{
    public interface ICompanyService : IEntityServiceBase
    {
        Task<Response<CompanyDetailsDto>> GetCompanyAsync(Guid id);

        Task<Response<List<CompanyDto>>> GetCompaniesAsync(
            Request<CompaniesCriteria> request);

        Task<Response<List<HolidayDto>>> GetHolidaysAsync(Guid id);

        Task<Response<List<SettingCategoryDto>>> GetCompanySettingsAsync(
            Guid id,
            Request<CompanySettingsCriteria> request);

        Task<Response<List<SettingCategoryDto>>> UpdateCompanySettingsAsync(
            Guid id,
            SettingCategoriesUpdateDto payload);
    }
}

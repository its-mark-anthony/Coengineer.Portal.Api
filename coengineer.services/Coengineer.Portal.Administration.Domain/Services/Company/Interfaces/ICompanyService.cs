using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public interface ICompanyService : IEntityServiceBase
    {
        Task<Response<CompanyDetailsDto>> GetCompanyAsync(Guid id);

        Task<Response<List<CompanyDto>>> GetCompaniesAsync(CompaniesCriteriaDto request);

        Task<Response<List<HolidayDto>>> GetHolidaysAsync(Guid id);

        Task<Response<List<CompanyHolidayDto>>> GetCompanyHolidaysAsync(Guid? companyId = null);

        Task<Response<List<SettingCategoryDto>>> GetCompanySettingsAsync();

        Task<Response<List<SettingCategoryDto>>> UpdateCompanySettingsAsync(
            Guid settingId,
            SettingUpdateDto payload);
    }
}

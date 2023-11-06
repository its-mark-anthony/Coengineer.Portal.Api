using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiCompanyService : IApiClientBase
    {
        Task<Response<List<HolidayDto>>> GetHolidaysAsync(
            Guid id);

        Task<Response<List<SettingCategoryDto>>> GetSettingsAsync();

        Task<Response<List<SettingCategoryDto>>> UpdateSettingsAsync(
            Guid settingId,
            SettingUpdateDto payload);
    }
}

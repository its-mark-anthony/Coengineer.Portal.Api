using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiCompanyService : IApiClientBase
    {
        Task<Response<CompanyDetailsDto>> GetCompanyAsync(
            Guid id,
            ApiRequester requester);

        Task<Response<List<CompanyDto>>> SearchCompaniesAsync(
            CompaniesCriteria criteria,
            ApiRequester requester);

        Task<Response<List<CompanyDto>>> SearchCompaniesAsync(
            CompaniesCriteriaDto criteria,
            ApiRequester requester);

        Task<Response<List<HolidayDto>>> GetHolidaysAsync(
            Guid id);
    }
}

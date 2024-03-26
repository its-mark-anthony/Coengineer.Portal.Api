using Nager.Date;
using Nager.Date.Models;

namespace Coengineer.Portal.PublicDates
{
    public interface IDateApiClient
    {
        Task<List<NagerDateResponse>?> GetPublicHolidays(int year, CountryCode countryCode);
    }
}

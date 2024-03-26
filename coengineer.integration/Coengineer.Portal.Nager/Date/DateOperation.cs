using Microsoft.Extensions.Logging;

using Nager.Date;

namespace Coengineer.Portal.PublicDates
{
    public class DateOperation : IDateOperation
    {
        private readonly ILogger<DateOperation> _logger;
        private readonly IDateApiClient _apiClient;

        public DateOperation(
            ILogger<DateOperation> logger,
            IDateApiClient apiClient)
        {
            _logger = logger;
            _apiClient = apiClient;
        }

        public async Task<IEnumerable<PublicHolidayDto>?> GetGlobalPublicHolidaysAsync(
            int year,
            string countryCode,
            string subCode)
        {
            try
            {
                if (!Enum.TryParse<CountryCode>(countryCode, out var countryCodeEnum))
                {
                    _logger.LogError($"PublicDate: Invalid country code : {countryCode}");
                    return null;
                }

                var holidays = await _apiClient.GetPublicHolidays(year, countryCodeEnum);
                return holidays?
                    .Where(holiday => holiday.Global || (holiday.Counties?.Contains(subCode) ?? true))
                    .Select(holiday => new PublicHolidayDto
                    {
                       Date = holiday.Date,
                       Global = holiday.Global,
                       LocalName = holiday.LocalName,
                       Name = holiday.Name,
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Public Date error : {ex.Message}");
                return null;
            }
        }
    }
}

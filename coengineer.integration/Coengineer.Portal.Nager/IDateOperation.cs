namespace Coengineer.Portal.PublicDates
{
    public interface IDateOperation
    {
        Task<IEnumerable<PublicHolidayDto>?> GetGlobalPublicHolidaysAsync(
            int year,
            string countryCode,
            string subCode);
    }
}
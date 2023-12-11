using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class CurrencyMapping
    {
        public static CurrencyDto MapToCurrencyDto(Currency currency)
        {
            return currency == null ? null : new CurrencyDto
            {
                Id = currency.Id,
                Code = currency.Code,
                NumCode = currency.NumCode,
                Symbol = currency.Symbol,
            };
        }
    }
}

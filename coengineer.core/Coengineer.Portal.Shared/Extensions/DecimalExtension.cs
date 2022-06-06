namespace Coengineer.Portal.Shared
{
    public static class DecimalExtension
    {
        /// <summary>
        /// Round off the decimal value based on the decimal place
        /// </summary>
        /// <param name="input">Input decimal value</param>
        /// <param name="placeholder">Decimal place</param>
        public static decimal RoundOff(this decimal input, int decimalPlace)
        {
            return decimal.Round(input, decimalPlace);
        }
    }
}

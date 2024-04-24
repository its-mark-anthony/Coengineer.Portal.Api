using System;
using System.Globalization;

namespace Coengineer.Portal.Core
{
    public static class EntityItemExtension
    {
        public static string ToCurrencyString<T>(this T value)
        {
            var returnStr = string.Empty;
            var valueType = value.GetType();

            if (valueType == typeof(decimal))
            {
                decimal valueDec = Convert.ToDecimal(value);
                returnStr = string.Format(new CultureInfo("en-AU"), "{0:C}", valueDec);
            }

            return returnStr;
        }

        public static string ToPercentageString<T>(this T value)
        {
            var returnStr = string.Empty;
            var valueType = value.GetType();

            if (valueType == typeof(int))
            {
                int valueDec = Convert.ToInt32(value);
                returnStr = valueDec.ToString("P1", CultureInfo.InvariantCulture);
            }

            return returnStr;
        }
    }
}

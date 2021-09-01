using System;
using System.Text;

namespace Coengineer.Portal.Shared
{
    public static class EnumExtension
    {
        /// <summary>
        /// Converts enum type to its equivalent string
        /// </summary>
        /// <param name="enumValue">Enum to be converted into string</param>
        public static string ToFormattedString(this Enum enumValue)
        {
            if (enumValue == null) return string.Empty;
            var stringVal = enumValue.ToString();
            var stringBuilder = new StringBuilder();

            for (var i = 0; i < stringVal.Length; i++)
            {
                if (char.IsUpper(stringVal[i]))
                {
                    stringBuilder.Append(" ");
                }
                stringBuilder.Append(stringVal[i]);
            }
            return stringBuilder.ToString();
        }
    }
}

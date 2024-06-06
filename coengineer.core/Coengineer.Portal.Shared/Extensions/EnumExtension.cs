using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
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

        /// <summary>
        /// Converts enum type to its equivalent string with dash in between upper characters
        /// </summary>
        /// <param name="enumValue"></param>
        /// <returns></returns>
        public static string ToContainerFormattedString(this Enum enumValue)
        {
            if (enumValue == null) return string.Empty;
            var stringVal = enumValue.ToString();
            var stringBuilder = new StringBuilder();

            stringBuilder.Append(stringVal.First());
            for (var i = 1; i < stringVal.Length; i++)
            {
                if (char.IsUpper(stringVal[i]))
                {
                    stringBuilder.Append("-");
                }
                stringBuilder.Append(stringVal[i]);
            }

            return stringBuilder.ToString();
        }

        /// <summary>
        /// Get the description of the enum value
        /// </summary>
        /// <param name="value">Enum value</param>
        /// <returns>Description of the enum value</returns>
        public static string GetDescription(this Enum value)
        {
            FieldInfo fi = value.GetType().GetField(value.ToString());

            DescriptionAttribute[] attributes = fi.GetCustomAttributes(typeof(DescriptionAttribute), false) as DescriptionAttribute[];

            if (attributes != null && attributes.Any())
            {
                return attributes.First().Description;
            }

            return value.ToFormattedString();
        }
    }
}

using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Coengineer.Portal.Idp.Shared
{
    public static class StringExtension
    {
        /// <summary>
        /// Converts current string to snake-case
        /// </summary>
        /// <param name="input">Input string to be converted</param>
        public static string ToSnakeCase(this string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return input;

            var startUnderscores = Regex.Match(input, @"^_+");
            return $"{ startUnderscores }{ Regex.Replace(input, @"([a-z0-9])([A-Z])", "$1_$2").ToLower() }";
        }

        /// <summary>
        /// Converts current string to camelCase
        /// </summary>
        /// <param name="input">Input string to be converted</param>
        public static string ToCamelCase(this string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return input;

            input = input.ToPascalCase();
            return $"{ Char.ToLowerInvariant(input[0]) }{ input[1..] }";
        }

        /// <summary>
        /// Converts current string to PascalCase
        /// </summary>
        /// <param name="input">Input string to be converted</param>
        public static string ToPascalCase(this string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return input;

            StringBuilder builder = new();
            foreach (var word in input.Split(" "))
            {
                foreach (var dashWord in word.Split("-"))
                {
                    if (string.IsNullOrWhiteSpace(dashWord)) continue;

                    var pascalDashWord = $"{ dashWord[0].ToString().ToUpper() }{ dashWord[1..] }";
                    builder.Append(pascalDashWord);
                }
            }

            return builder.ToString();
        }
    }
}

using System;
using System.Text;
using System.Text.RegularExpressions;

namespace Coengineer.Portal.Core
{
    public static class StringExtension
    {
        public static string ToSnakeCase(this string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return input;

            var startUnderscores = Regex.Match(input, @"^_+");
            return $"{ startUnderscores }{ Regex.Replace(input, @"([a-z0-9])([A-Z])", "$1_$2").ToLower() }";
        }

        public static string ToCamelCase(this string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return input;

            input = input.ToPascalCase();
            return $"{ Char.ToLowerInvariant(input[0]) }{ input.Substring(1) }";
        }

        public static string ToPascalCase(this string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return input;

            StringBuilder builder = new StringBuilder();
            foreach (var word in input.Split(" "))
            {
                foreach (var dashWord in word.Split("-"))
                {
                    var pascalDashWord = $"{ dashWord[0].ToString().ToUpper() }{ dashWord.Substring(1) }";
                    builder.Append(pascalDashWord);
                }
            }

            return builder.ToString();
        }
    }
}

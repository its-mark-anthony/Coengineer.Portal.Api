using System;
using System.Globalization;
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

            var textInfo = new CultureInfo("en-US", false).TextInfo;
            var pascalCase = textInfo
                .ToTitleCase(input.Replace("_", " ").Replace("-", " "))
                .Replace(" ", string.Empty);

            return pascalCase;
        }
    }
}

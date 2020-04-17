using System.Text.RegularExpressions;

namespace Coengineer.Portal.Shared
{
    public static class StringExtention
    {
        public static string ToSnakeCase(this string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return input;

            var startUnderscores = Regex.Match(input, @"^_+");
            return $"{ startUnderscores }{ Regex.Replace(input, @"([a-z0-9])([A-Z])", "$1_$2").ToLower() }";
        }
    }
}

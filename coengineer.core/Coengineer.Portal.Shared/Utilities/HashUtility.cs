using System.Security.Cryptography;
using System.Text;

namespace Coengineer.Portal.Shared
{
    public static class HashUtility
    {
        public static string GetHashString(string inputString)
        {
            if (string.IsNullOrEmpty(inputString))
            {
                return string.Empty;
            }

            HashAlgorithm algorithm = SHA256.Create();

            var outputBytes = Encoding.UTF8.GetBytes(inputString);
            var hash = algorithm.ComputeHash(outputBytes);

            var stringBuilder = new StringBuilder();
            foreach (byte outputByte in hash)
            {
                stringBuilder.Append(outputByte.ToString("x2"));
            }

            return stringBuilder.ToString();
        }
    }
}

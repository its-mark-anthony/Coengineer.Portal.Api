using System;
using System.Linq;
using System.Text;

namespace Coengineer.Portal.Shared
{
    public static class HexUtility
    {
        /// <summary>
        /// Converts string to hexadecimal string
        /// </summary>
        public static string HexEncode(string input)
        {
            byte[] outputBytes = Encoding.ASCII.GetBytes(input);

            var hexString = BitConverter.ToString(outputBytes);
            hexString = hexString.Replace("-", string.Empty).ToLower();

            return hexString;
        }

        /// <summary>
        /// Converts a hexadecimal string back to original string
        /// </summary>
        public static string HexDecode(string hexString)
        {
            if (hexString == null || (hexString.Length & 1) == 1)
            {
                throw new ArgumentException("Invalid hex string.");
            }

            var sb = new StringBuilder();
            for (var i = 0; i < hexString.Length; i += 2)
            {
                var hexChar = hexString.Substring(i, 2);
                sb.Append((char)Convert.ToByte(hexChar, 16));
            }

            return sb.ToString();
        }

        /// <summary>
        /// Converts a hexadecimal string to byte array.
        /// </summary>
        public static byte[] HexStringToByteArray(string hexString)
        {
            try
            {
                return Enumerable.Range(0, hexString.Length)
                             .Where(x => x % 2 == 0)
                             .Select(x => Convert.ToByte(hexString.Substring(x, 2), 16))
                             .ToArray();
            }
            catch
            {
                return null;
            }
        }
    }
}

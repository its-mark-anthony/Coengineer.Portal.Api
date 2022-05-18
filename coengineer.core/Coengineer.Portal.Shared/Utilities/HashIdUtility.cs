using HashidsNet;

namespace Coengineer.Portal.Shared
{
    public static class HashIdUtility
    { 
        /// <summary>
        /// Encode item via HashIds
        /// </summary>
        /// <param name="item">Long number</param>
        /// <returns></returns>
        public static string EncodeHash(long item)
        {
            var hashId = new Hashids(EnvironmentConstants.HashIdSalt);
            return hashId.EncodeLong(item);
        }

        /// <summary>
        /// Decode string via HashIds
        /// </summary>
        /// <param name="item">Long number</param>
        /// <returns></returns>
        public static long DecodeHash(string encodedString)
        {
            var hashId = new Hashids(EnvironmentConstants.HashIdSalt);
            return hashId.DecodeSingleLong(encodedString);
        }
    }
}

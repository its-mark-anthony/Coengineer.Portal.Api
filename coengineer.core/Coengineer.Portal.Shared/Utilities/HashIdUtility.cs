using HashidsNet;
using System;

namespace Coengineer.Portal.Shared
{
    public static class HashIdUtility
    {
        /// <summary>
        /// Encode item via HashIds
        /// </summary>
        /// <param name="saltkey">The salt key for the hash.</param>
        /// <param name="item">The number to be hashed.</param>
        /// <returns>The encoded hashcode.</returns>
        public static string EncodeHash(string saltkey, long item)
        {
            var hashId = new Hashids(saltkey);
            return hashId.EncodeLong(item);
        }

        /// <summary>
        /// Decode string via HashIds
        /// </summary>
        /// <param name="saltkey">The salt key for the hash.</param>
        /// <param name="encodedString">The encoded string.</param>
        /// <returns>The decoded hashcode.</returns>
        public static long DecodeHash(string saltkey, string encodedString)
        {
            var hashId = new Hashids(saltkey);
            return hashId.DecodeSingleLong(encodedString);
        }

        /// <summary>
        /// Generates random hash code based on provided item
        /// </summary>
        /// <param name="item">The number to be hashed.</param>
        /// <returns>The generated hashcode.</returns>
        public static string GenerateRandomHash(long item)
        {
            var hashId = new Hashids(Guid.NewGuid().ToString());
            return hashId.EncodeLong(item);
        }
    }
}

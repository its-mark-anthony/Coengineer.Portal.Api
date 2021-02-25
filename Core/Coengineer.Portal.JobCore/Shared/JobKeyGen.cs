using Coengineer.Portal.Shared;

namespace Coengineer.Portal.JobCore
{
    public static class JobKeyGen
    {
        public static string GenerateRoutingKey(string prefix, string company, string salt)
        {
            var hash = HashUtility.GetHashString(company ?? salt ?? string.Empty);

            return $"{prefix ?? string.Empty}.{hash}";
        }
    }
}

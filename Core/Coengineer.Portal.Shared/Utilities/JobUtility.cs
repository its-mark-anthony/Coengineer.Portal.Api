namespace Coengineer.Portal.Shared
{
    public static class JobUtility
    {
        public static string GenerateRoutingKey(string prefix, string company, string salt)
        {
            var hash = HashUtility.GetHashString(company ?? salt ?? string.Empty);

            return $"{prefix ?? string.Empty}.{hash}";
        }

        public static string GenerateJobExchange(string prefix)
        {
            return $"{prefix}.jobs";
        }

        public static string GenerateJobQueue(string prefix)
        {
            return $"{prefix}-jobs";
        }
    }
}

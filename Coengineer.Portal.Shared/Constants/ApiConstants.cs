namespace Coengineer.Portal.Shared
{
    public static class ApiConstants
    {
        // Custom Headers
        public const string HttpHeaderTotalCount = "Total-Count";

        public const string HttpHeaderPage = "Page";

        public const string HttpHeaderPageSize = "Page-Size";

        public const string HttpHeaderHasMore = "Has-More";

        public const string HttpHeaderAuthorization = "Authorization";

        public const string CorsPolicyName = "PeerlancersCorsPolicy";

        public const string CacheProfileDefault = "Default";

        public const string CacheProfileNever = "Never";

        public const string CacheProfileMax = "Max";

        public const int MaximumPerSize = 100;

        public const string CoengineerPolicyName = "CoengineerCorsPolicy";

        public const string TimesheetCorsPolicyName = "CoengineerTimesheetCorsPolicy";

        public const string ProjectCorsPolicyName = "CoengineerProjectCorsPolicy";

        public const string UserCorsPolicyName = "CoengineerUserCorsPolicy";

        public const string ApproverCorsPolicyName = "CoengineerApproverCorsPolicy";
    }
}

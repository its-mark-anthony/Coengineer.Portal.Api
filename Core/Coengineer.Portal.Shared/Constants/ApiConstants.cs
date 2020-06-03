namespace Coengineer.Portal.Shared
{
    public static class ApiConstants
    {
        #region API Headers
        public const string HttpHeaderTotalCount = "Total-Count";

        public const string HttpHeaderPage = "Page";

        public const string HttpHeaderPageSize = "Page-Size";

        public const string HttpHeaderHasMore = "Has-More";

        public const string HttpHeaderAuthorization = "Authorization";

        public const string HttpSchemeBearer = "Bearer";
        #endregion

        #region Caching
        public const string CacheProfileDefault = "Default";

        public const string CacheProfileNever = "Never";

        public const string CacheProfileMax = "Max";
        #endregion

        #region CorsPolicy
        public const string CoengineerPolicyName = "CoengineerCorsPolicy";

        public const string TimesheetCorsPolicyName = "CoengineerTimesheetCorsPolicy";

        public const string ProjectCorsPolicyName = "CoengineerProjectCorsPolicy";

        public const string UserCorsPolicyName = "CoengineerUserCorsPolicy";

        public const string ApproverCorsPolicyName = "CoengineerApproverCorsPolicy";

        public const string TimeoffCorsPolicyName = "CoengineerTimeoffCorsPolicy";
        #endregion

        #region Date Formats
        //public const string DefaultMainDateFormat = "yyyy-MM-ddTHH:mm:ss.fff'Z'";

        //public const string DefaultSubDateFormat = "yyyy-MM-ddTHH:mm:ss'Z'";

        //public const string DefaultDateNoTimeFormat = "yyyy-MM-dd";

        public const string DefaultDateTimeFormat = "yyyy-MM-ddTHH:mm:ssZ";

        public const string DefaultDateFormat = "yyyy-MM-dd";

        public const string DefaultTimeFormat = "HH:mm:ss";
        #endregion

        #region DB Search Setup

        public const int DefaultPageIndex = 1;

        public const int DefaultPageSize = 0;

        public const int MaximumPageSize = 1000;

        #endregion

        #region Authentication

        public const string ClaimUserId = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier";

        public const string ClaimGivenName = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname";

        public const string ClaimSurname = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname";

        public const string ClaimEmail = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress";

        public const string ClaimMobilePhone = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/mobilephone";

        #endregion

        #region Documentation
        public const string DocumentVersion = "v1";

        public const string DocumentTitle = "Coengineer Portal API 1.0";

        public const string DocumentDescription = "Documentation for Coengineer Portal API.";
        #endregion
    }
}

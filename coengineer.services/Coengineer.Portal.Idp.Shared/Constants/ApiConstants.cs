namespace Coengineer.Portal.Idp.Shared
{
    public class AuthConstants
    {
        #region CorsPolicy
        public const string CorsPolicyName = "IdpCorsPolicy";
        #endregion

        #region DB Search Setup
        public const int DefaultPageIndex = 1;

        public const int DefaultPageSize = 0;

        public const int MaximumPageSize = 1000;

        public const int MaximumDescendantsCount = 5;
        #endregion

        #region ApiHeaders
        public const string HttpHeaderAuthorization = "Authorization";
        #endregion

        #region ApiRoutes
        public const string ApiRouteHome = "home";

        public const string ApiRouteAccount = "account";

        public const string ApiRouteRoles = "roles";
        #endregion

        #region Roles
        public const string RoleInternalSysAdmin = "SystemAdministrator";

        public const string RoleInternalAdmin = "InternalAdministrator";

        public const string RoleInternalManager = "InternalManager";

        public const string RoleInternalUser = "InternalUser";
        #endregion
    }
}

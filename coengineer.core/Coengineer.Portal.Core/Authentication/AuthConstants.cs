namespace Coengineer.Portal.Core
{
    public static class AuthClaims
    {
        public const string UserId = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier";
        public const string AuthId = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/authenticationidentifier";
        public const string TenantId = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/tenantidentifier";
        public const string TenantName = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/tenantname";
        public const string CompanyId = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/companyidentifier";
        public const string CompanyName = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/companyname";
        public const string GivenName = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname";
        public const string MiddleName = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/middlename";
        public const string Surname = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname";
        public const string Email = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress";
        public const string MobilePhone = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/mobilephone";
        public const string Timezone = "http://schemas.microsoft.com/ws/2008/06/identity/claims/timezone";
        public const string Role = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";
    }
}

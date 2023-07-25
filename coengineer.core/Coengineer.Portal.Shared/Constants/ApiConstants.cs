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

        public const string HttpHeaderUserId = "User-Id";

        public const string HttpHeaderCompanyId = "Company-Id";

        public const string HttpHeaderBypassSecurity = "Bypass-Security";

        public const string HttpSchemeBearer = "Bearer";
        #endregion

        #region Api Routes
        public const string ApiRouteHome = "home";

        public const string ApiRouteUsers = "users";

        public const string ApiRouteProjects = "projects";

        public const string ApiRouteIdentity = "identity";

        public const string ApiRouteReports = "reports";

        public const string ApiRouteTimeOffs = "timeoffs";

        public const string ApiRouteTimesheets = "timesheets";

        public const string ApiRouteRoles = "roles";

        public const string ApiRouteApprovers = "approvers";

        public const string ApiRouteApprovalPaths = "approval-paths";

        public const string ApiRouteApprovalHistories = "approval-histories";

        public const string ApiRouteModules = "modules";

        public const string ApiRouteProjectManagers = "project-managers";

        public const string ApiRouteCompanies = "companies";

        public const string ApiRouteDepartments = "departments";

        public const string ApiRoutePositions = "positions";

        public const string ApiRouteGlobalSettings = "global-settings";

        public const string ApiRouteJobs = "jobs";

        public const string ApiRouteApprovals = "approvals";

        public const string ApiRouteAttachments = "attachments";

        public const string ApiRouteProcurements = "procurements";

        public const string ApiRouteInvoices = "invoices";

        public const string ApiRouteDeliveries = "deliveries";

        public const string ApiRouteVendors = "vendors";

        public const string ApiRouteInformations = "informations";

        public const string ApiRouteSettings = "settings";

        public const string ApiRouteProfiles = "profiles";


        public const string ApiRouteAdministrationLookup = "lookup";

        public const string ApiRouteEngineeringDbAssets = "assets";

        public const string ApiRouteEngineeringDbProjects = "projects"; 

        public const string ApiRouteEngineeringDbLookup = "engineeringdb/lookup";

        public const string ApiRouteEngineeringDbDeviceTypes = "device-types";

        public const string ApiRouteEngineeringDbCables = "cables";

        public const string ApiRouteEngineeringDbIoList = "io-list";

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
        public const string DefaultDateTimeFormat = "uuuu'-'MM'-'dd'T'HH':'mm':'ss;FFFFFF'Z'";

        public const string DefaultDateFormat = "yyyy-MM-dd";

        public const string DefaultTimeFormat = "HH:mm:ss";

        public const string DefaultDocumentDateTimeFormat = "yyyyMMdd_HHmmss";
        #endregion

        #region Date and Time Related
        public const int DaysInWeek = 7;
        public const int BusinessDaysInWeek = 5;

        public const int FullDayHours = 8;
        public const int HalfDayHours = 4;
        public const int ZeroHours = 0;

        public const int MinutesPerHour = 60;
        public const int SecondsPerHour = 3600;
        public const int HoursPerDay = 24;

        public const string DefaultTimeZone = "Australia/Sydney";
        public const string DefaultCountyCode = "AUS-NSW";
        #endregion

        #region DB Search Setup

        public const int DefaultPageIndex = 1;

        public const int DefaultPageSize = 0;

        public const int MaximumPageSize = 1000;

        public const int MaximumDescendantsCount = 5;

        #endregion

        #region Authentication

        public const string ClaimUserId = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier";

        public const string ClaimGivenName = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname";

        public const string ClaimSurname = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname";

        public const string ClaimEmail = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress";

        public const string ClaimMobilePhone = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/mobilephone";

        public const string ClaimRole = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";

        #endregion

        #region Documentation
        public const string DocumentVersion = "v1";

        public const string DocumentTitle = "Coengineer Portal API 1.0";

        public const string DocumentDescription = "Documentation for Coengineer Portal API.";

        public const string DocumentAuthor = "Coengineer";
        #endregion

        #region Message
        public const string ErrorMessageSeparator = ";";

        public const string NoDataToDisplay = "No data to display";

        public const string AutoApproveComment = "Auto-Approve for Same Approver";
        #endregion

        #region Delimeters
        public const string DelimeterComma = ",";
        #endregion

        #region Excel Related
        public const string InitialRowAddress = "A1";
        #endregion

        #region Enumeration
        public const string EnumNone = "None";
        #endregion

        #region RabbitMQ
        public const string JobPrefix = "coengineer.job.route";
        public const string JobSalt = "coengineer.job.salt";
        public const string JobDefaultTopic = "amq.topic";
        #endregion

        #region Currency Format
        public const string DefaultStringCurrencyFormat = "#,##0.00";
        #endregion

        #region Decimal Format
        public const string DefaultStringDecimalFormat = "#,##0.0";
        #endregion

        #region Settings
        public const string SettingCompanyGeneral = "company.general.settings";
        public const string SettingUserGeneral = "user.general.settings";
        #endregion

    }
}

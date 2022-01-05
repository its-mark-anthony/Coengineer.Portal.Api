using System.Reflection;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Api
{
    public static class ApiClientConfiguration
    {
        public static IServiceCollection ConfigureApiClient(this IServiceCollection services)
        {
            services.AddSingleton<IApiClientConfig, ApiClientConfig>(service =>
            {
                var environmentConfig = service.GetRequiredService<IEnvironmentSettings>();
                return new ApiClientConfig()
                {
                    TimesheetUrl = environmentConfig.TimesheetUrl,
                    ProjectUrl = environmentConfig.ProjectUrl,
                    AdministrationUrl = environmentConfig.AdministrationUrl
                };
            });
            services.AddSingleton<IHttpClientOptions, HttpClientOptions>();

            services.RegisterHttpClientServices<IApiClientBase>(
                "Coengineer.Portal.ApiClient");
            //services.AddHttpClient<IApiJobService, ApiJobService>();
            //services.AddHttpClient<IApiAttachmentService, ApiAttachmentService>();
            //services.AddHttpClient<IApiRoleService, ApiRoleService>();
            //services.AddHttpClient<IApiIdentityService, ApiIdentityService>();
            //services.AddHttpClient<IApiUserService, ApiUserService>();
            //services.AddHttpClient<IApiModuleService, ApiModuleService>();
            //services.AddHttpClient<IApiApproverService, ApiApproverService>();
            //services.AddHttpClient<IApiApprovalPathService, ApiApprovalPathService>();
            //services.AddHttpClient<IApiReportService, ApiReportService>();
            //services.AddHttpClient<IApiProjectService, ApiProjectService>();
            //services.AddHttpClient<IApiProjectClientEngagementService, ApiProjectClientEngagementService>();
            //services.AddHttpClient<IApiTimesheetService, ApiTimesheetService>();
            //services.AddHttpClient<IApiTimeoffService, ApiTimeoffService>();
            //services.AddHttpClient<IApiProjectManagerService, ApiProjectManagerService>();
            //services.AddHttpClient<IApiCompanyService, ApiCompanyService>();
            //services.AddHttpClient<IApiDepartmentService, ApiDepartmentService>();
            //services.AddHttpClient<IApiPositionService, ApiPositionService>();
            //services.AddHttpClient<IApiTaskHoursService, ApiTaskHoursService>();
            //services.AddHttpClient<IApiApprovalService, ApiApprovalService>();
            //services.AddHttpClient<IApiAttachmentService, ApiAttachmentService>();

            services.AddSingleton<IReportGenerateDirector, ReportGenerateDirector>();

            return services;
        }
    }
}

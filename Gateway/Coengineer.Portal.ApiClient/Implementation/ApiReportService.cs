using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiReportService : ApiClientFactoryBase<
        ReportDto,
        ReportDetailsDto,
        ReportCreateDto,
        ReportUpdateDto>, IApiReportService
    {
        private readonly IApiUserService _apiUsersService;
        private readonly IApiTimesheetService _apiTimesheetService;
        private readonly IApiTimeoffService _apiTimeoffService;

        public ApiReportService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiReportService> logger,
            IApiUserService apiUsersService,
            IApiTimesheetService apiTimesheetService,
            IApiTimeoffService apiTimeoffService) :
          base(httpClient, httpClientOptions, logger, apiConfig.AdministrationUrl, ApiConstants.ApiRouteReports)
        {
            _apiUsersService = apiUsersService;
            _apiTimesheetService = apiTimesheetService;
            _apiTimeoffService = apiTimeoffService;
        }

        public async Task<ServiceCollectionResponse<TimesheetReportDto>> GenerateTimesheetReport(Guid id, TimesheetReportDto payload, Paging paging)
        {
            try
            {
                // Get Report via Report ID
                var getReportResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync($"/{ ApiRoute }/{ id }");
                if (!getReportResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, ApiRoute, id));

                // Get Timesheets via Request Query
                var request = payload.CreateReportDbRequest();
                var getTimesheetReportsResponse = await _apiTimesheetService.GetTimesheetReportsAsync(request);
                if (!getTimesheetReportsResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllErrorModule, "timesheets"));

                // Get Users via Timesheet User Ids
                var usersBuilder = new ExpressionQueryBuilder()
                    .AddOperator(ExpressionConstants.OrOperator);
                foreach (var timesheet in getTimesheetReportsResponse.Data)
                    usersBuilder.SetProperty(nameof(UserDto.Id), timesheet.UserId);
                var userReponse = await _apiUsersService.GetEntitiesAsync(
                    new DbRequest(usersBuilder.BuildExpressionQuery(), pageSize: int.MaxValue),
                    ApiRequester.Admin);

                //  Retrieve Data
                var report = MapApiEntityResponseAsync<ReportDetailsDto>(getReportResponse.Content).Result.Data;
                var timesheetReports = getTimesheetReportsResponse.Data.AsQueryable();
                var users = userReponse.Data;

                // Combine User and Timesheet
                foreach (var timesheetReport in timesheetReports)
                {
                    var user = users.FirstOrDefault(user => user.Id.Equals(timesheetReport.UserId));
                    if (user != null)
                    {
                        timesheetReport.UserId = user.Id;
                        timesheetReport.FirstName = user.FirstName;
                        timesheetReport.LastName = user.LastName;
                        timesheetReport.Email = user.Email;
                        timesheetReport.MobilePhone = user.MobilePhone;
                    }
                }

                // Group data if necessary, and build the report
                var aggregateOperators = CommonUtility.GetGroupRequiredOperators();
                var isGroupped = report.ReportColumns.Any(reportColumn => aggregateOperators.Contains(reportColumn.Operator));
                if (isGroupped)
                {
                    var groupExpression = ExpressionUtility.BuildGroupByExpression<TimesheetReportDto>(report.ReportColumns.Select(reportColumn => reportColumn.Column.Field));
                    timesheetReports = timesheetReports
                        .GroupBy(groupExpression)
                        .Select(timesheetReport => (new ReportBuilder<TimesheetReportDto>(timesheetReport)).BuildReportEntity(report));
                }
                else
                {
                    timesheetReports = timesheetReports
                        .Select(timesheetReport => (new ReportBuilder<TimesheetReportDto>(new[] { timesheetReport })).BuildReportEntity(report));
                }

                // Apply post filtering and paging
                timesheetReports = timesheetReports
                    .ConditionalWhere(() => payload.TotalHours.HasValue,
                        userTimesheet => userTimesheet.TotalHours.Equals(payload.TotalHours.Value));
                var dataCount = timesheetReports.Count();
                timesheetReports = timesheetReports
                    .ApplyPaging(paging);

                return new ServiceCollectionResponse<TimesheetReportDto>(timesheetReports.ToList(), dataCount);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimesheetReportDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<TimeoffReportDto>> GenerateTimeoffReport(Guid id, TimeoffReportDto payload, Paging paging)
        {
            // Get Report via Report ID
            var getReportResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync($"/{ ApiRoute }/{ id }");
            if (!getReportResponse.IsSuccessStatusCode)
                throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, ApiRoute, id));

            // Get Timeoffs via Request Query
            var request = payload.CreateReportDbRequest();
            var getTimeoffReportsResponse = await _apiTimeoffService.GetTimeoffReportsAsync(request);
            if (!getTimeoffReportsResponse.IsSuccessful)
                throw new Exception(Resource.GetString(CoreResource.RetrieveAllErrorModule, "timeoffs/reports"));

            // Get Users via Timeoff User Ids
            var usersBuilder = new ExpressionQueryBuilder()
                .AddOperator(ExpressionConstants.OrOperator);
            foreach (var timeoff in getTimeoffReportsResponse.Data)
                usersBuilder.SetProperty(nameof(UserDto.Id), timeoff.UserId);
            var userReponse = await _apiUsersService.GetEntitiesAsync(
                new DbRequest(usersBuilder.BuildExpressionQuery(), pageSize: int.MaxValue),
                ApiRequester.Admin);

            //  Retrieve Data
            var report = MapApiEntityResponseAsync<ReportDetailsDto>(getReportResponse.Content).Result.Data;
            var timeoffReports = getTimeoffReportsResponse.Data.AsQueryable();
            var users = userReponse.Data;

            // Combine User and Timeoff
            foreach (var timeoffReport in timeoffReports)
            {
                var user = users.FirstOrDefault(user => user.Id.Equals(timeoffReport.UserId));
                if (user != null)
                {
                    timeoffReport.FirstName = user.FirstName;
                    timeoffReport.LastName = user.LastName;
                    timeoffReport.Email = user.Email;
                    timeoffReport.MobilePhone = user.MobilePhone;
                }
            }

            // Group data if necessary, and build the report
            var aggregateOperators = CommonUtility.GetGroupRequiredOperators();
            var isGroupped = report.ReportColumns.Any(reportColumn => aggregateOperators.Contains(reportColumn.Operator));
            if (isGroupped)
            {
                var groupExpression = ExpressionUtility.BuildGroupByExpression<TimeoffReportDto>(report.ReportColumns.Select(a => a.Column.Field));
                timeoffReports = timeoffReports
                    .GroupBy(groupExpression)
                    .Select(timeoffReport => (new ReportBuilder<TimeoffReportDto>(timeoffReport)).BuildReportEntity(report));
            }
            else
            {
                timeoffReports = timeoffReports
                    .Select(timeoffReport => (new ReportBuilder<TimeoffReportDto>(new[] { timeoffReport })).BuildReportEntity(report));
            }

            // Apply post filtering and paging
            timeoffReports = timeoffReports
                .ConditionalWhere(() => payload.DurationInHours.HasValue,
                    userTimeoff => userTimeoff.DurationInHours.Equals(payload.DurationInHours.Value));
            var dataCount = timeoffReports.Count();
            timeoffReports = timeoffReports
                .ApplyPaging(paging);

            return new ServiceCollectionResponse<TimeoffReportDto>(timeoffReports.ToList(), dataCount);
        }
    }
}

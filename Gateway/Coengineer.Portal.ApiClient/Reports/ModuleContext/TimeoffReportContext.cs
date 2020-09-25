using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public class TimeoffReportContext : ReportContextBase
    {
        private readonly IApiUserService _apiUsersService;
        private readonly IApiTimeoffService _apiTimeoffService;

        public TimeoffReportContext(
            IApiUserService apiUsersService,
            IApiTimeoffService apiTimeoffService)
        {
            _apiUsersService = apiUsersService;
            _apiTimeoffService = apiTimeoffService;
        }

        public override async Task<DataTable> GenerateTableAsync(
            dynamic payload,
            ReportDetailsDto report)
        {
            var paging = new Paging(ApiConstants.DefaultPageIndex, ApiConstants.MaximumPageSize);
            GenerateReportResponseDto generatedReport = await GenerateAsync(payload, report, paging);

            IEnumerable<TimeoffReportDto> timeoffReports = generatedReport.Entities
                .Select(timeoffReport => (TimeoffReportDto)ConvertToEntity<TimeoffReportDto>(timeoffReport));

            return timeoffReports.ConvertReportToDataTable(report);
        }

        public override async Task<GenerateReportResponseDto> GenerateAsync(
            dynamic payload,
            ReportDetailsDto report,
            Paging paging)
        {
            TimeoffReportDto timeoffPayload = ConvertToEntity<TimeoffReportDto>(payload);
            var userPayload = ReportConverter.ConvertToUserReport(timeoffPayload);
            var userRequest = ReportConverter.CreateReportDbRequest(userPayload);
            var userReponse = new ServiceCollectionResponse<UserDto>();
            if (userRequest != null)
            {
                userReponse = await _apiUsersService.GetEntitiesAsync(userRequest, ApiRequester.Admin);
                if (userReponse.IsSuccessful && userReponse.Data.Any())
                    timeoffPayload.UserIds = userReponse.Data.Select(user => user.Id);
                else
                    return new GenerateReportResponseDto();
            }

            // Get Timeoffs via Request Query
            var timeoffRequest = ReportConverter.CreateReportDbRequest(timeoffPayload);
            var timeoffResponse = await _apiTimeoffService.GetTimeoffReportsAsync(timeoffRequest == null ? new DbRequest() : timeoffRequest);
            if (!timeoffResponse.IsSuccessful)
                throw new Exception(Resource.GetString(CoreResource.RetrieveAllErrorModule, "timeoffs"));

            //  Retrieve Data
            var timeoffReports = timeoffResponse.Data.AsQueryable();
            if (userRequest == null)
            {
                // Get Users via Timeoff User Ids
                var usersBuilder = new ExpressionQueryBuilder()
                    .AddOperator(ExpressionConstants.OrOperator);
                foreach (var timeoff in timeoffResponse.Data)
                    usersBuilder.SetProperty(nameof(UserDto.Id), timeoff.UserId);
                userReponse = await _apiUsersService.GetEntitiesAsync(new DbRequest(usersBuilder.BuildExpressionQuery()), ApiRequester.Admin);
            }

            var users = userReponse.Data;

            // Combine User and Timeoff
            foreach (var timeoffReport in timeoffReports)
            {
                var user = users.FirstOrDefault(user => user.Id.Equals(timeoffReport.UserId));
                if (user != null)
                {
                    timeoffReport.UserId = user.Id;
                    timeoffReport.FirstName = user.FirstName;
                    timeoffReport.LastName = user.LastName;
                    timeoffReport.Email = user.Email;
                    timeoffReport.MobilePhone = user.MobilePhone;
                }
            }

            // Group data if necessary, and build the report
            var aggregateOperators = CommonUtility.GetGroupRequiredOperators();
            var isGroupped = report.ReportColumnGroups
                .Select(reportColumnGroup => reportColumnGroup.ReportColumns)
                .SelectMany(reportColumns => reportColumns)
                .Any(reportColumn => aggregateOperators.Contains(reportColumn.Operator));
            if (isGroupped)
            {
                var groupExpression = ExpressionUtility
                    .BuildGroupByExpression<TimeoffReportDto>(
                        report.ReportColumnGroups
                            .Select(reportColumnGroup => reportColumnGroup.ReportColumns)
                            .SelectMany(reportColumns => reportColumns)
                            .Select(reportColumn => reportColumn.Column.Field));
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
                .ConditionalWhere(() => timeoffPayload.DurationInHours.HasValue,
                    userTimeoff => userTimeoff.DurationInHours.Equals(timeoffPayload.DurationInHours.Value));
            var dataCount = timeoffReports.Count();
            timeoffReports = timeoffReports
                .ApplyPaging(paging);

            return new GenerateReportResponseDto()
            {
                Entities = timeoffReports.ToList(),
                TotalCount = dataCount
            };
        }
    }
}

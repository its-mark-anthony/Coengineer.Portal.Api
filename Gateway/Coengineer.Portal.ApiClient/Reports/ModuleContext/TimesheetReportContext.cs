using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public class TimesheetReportContext : ReportContextBase
    {
        private readonly IMapper _mapper;
        private readonly IApiUserService _apiUsersService;
        private readonly IApiProjectService _apiProjectService;
        private readonly IApiTimesheetService _apiTimesheetService;

        public TimesheetReportContext(
            IMapper mapper,
            IApiUserService apiUsersService,
            IApiProjectService apiProjectService,
            IApiTimesheetService apiTimesheetService)
        {
            _mapper = mapper;
            _apiUsersService = apiUsersService;
            _apiProjectService = apiProjectService;
            _apiTimesheetService = apiTimesheetService;
        }

        public override async Task<DataTable> GenerateTableAsync(
            dynamic payload,
            ReportDetailsDto report)
        {
            var paging = new Paging(ApiConstants.DefaultPageIndex, ApiConstants.MaximumPageSize);
            GenerateReportResponseDto generatedReport = await GenerateAsync(payload, report, paging);

            IEnumerable<TimesheetReportDto> timesheetReports = generatedReport.Entities
                .Select(timesheetReport => (TimesheetReportDto)ConvertToEntity<TimesheetReportDto>(timesheetReport));

            return timesheetReports.ConvertReportToDataTable(report);
        }

        public override async Task<GenerateReportResponseDto> GenerateAsync(
            dynamic payload,
            ReportDetailsDto report,
            Paging paging)
        {
            TimesheetReportDto timesheetPayload = ConvertToEntity<TimesheetReportDto>(payload);
            var userPayload = ReportConverter.ConvertToUserReport(timesheetPayload);
            var userRequest = ReportConverter.CreateReportDbRequest(userPayload);
            var userReponse = new ServiceCollectionResponse<UserDto>();
            if (!string.IsNullOrWhiteSpace(userRequest.FilterQuery))
            {
                userReponse = await _apiUsersService.GetEntitiesAsync(userRequest, ApiRequester.Admin);
                if (userReponse.IsSuccessful && userReponse.Data.Any())
                    timesheetPayload.UserIds = userReponse.Data.Select(user => user.Id);
                else
                    return new GenerateReportResponseDto();
            }

            if (timesheetPayload.ProjectName != null && timesheetPayload.ProjectName.Any())
            {
                IEnumerable<Guid> GetTasks(IEnumerable<ProjectTaskDto> tasks)
                {
                    var taskIds = new List<Guid>();
                    taskIds.AddRange(tasks.Select(task => task.Id));
                    var tasksWithSubTasks = tasks.Where(task => task.Tasks != null && task.Tasks.Count() > 0);
                    foreach (var task in tasksWithSubTasks)
                        taskIds.AddRange(GetTasks(task.Tasks));
                    return taskIds;
                }

                var builder = new ExpressionQueryBuilder()
                    .AddOperator(ExpressionConstants.OrOperator);
                foreach (var projectId in timesheetPayload.ProjectName)
                    builder.SetProperty(nameof(ProjectDto.Id), projectId);
                var request = await _apiProjectService.GetEntitiesAsync(
                    new DbRequest(builder.BuildExpressionQuery()),
                    ApiRequester.Admin);
                var taskIds = new List<Guid>();
                foreach (var project in request.Data)
                    taskIds.AddRange(GetTasks(project.Tasks).ToArray());
                if (!taskIds.Any()) taskIds.Add(Guid.Empty);

                timesheetPayload.TaskIds = taskIds;
            }

            // Get Timesheets via Request Query
            var timesheetRequest = ReportConverter.CreateReportDbRequest(timesheetPayload);
            var criteria = new TimesheetCriteria()
            {
                Request = timesheetRequest,
                TaskId = timesheetPayload.TaskIds
            };
            var timesheetResponse = await _apiTimesheetService.GetTimesheetReportsAsync(criteria);
            if (!timesheetResponse.IsSuccessful)
                throw new Exception(Resource.GetString(CoreResource.RetrieveAllErrorModule, "timesheets"));

            //  Retrieve Data
            var timesheetReports = timesheetResponse.Data.AsQueryable();
            if (string.IsNullOrWhiteSpace(userRequest.FilterQuery))
            {
                // Get Users via Timesheet User Ids
                var usersBuilder = new ExpressionQueryBuilder()
                    .AddOperator(ExpressionConstants.OrOperator);
                foreach (var timesheet in timesheetResponse.Data)
                    usersBuilder.SetProperty(nameof(UserDto.Id), timesheet.UserId);
                userReponse = await _apiUsersService.GetEntitiesAsync(
                    new DbRequest(usersBuilder.BuildExpressionQuery()),
                    ApiRequester.Admin);
            }

            var users = userReponse.Data;

            // Combine User and Timesheet
            foreach (var timesheetReport in timesheetReports)
            {
                var user = users.FirstOrDefault(user => user.Id.Equals(timesheetReport.UserId));
                if (user != null)
                    _mapper.Map(user, timesheetReport);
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
                    .BuildGroupByExpression<TimesheetReportDto>(
                        report.ReportColumnGroups
                            .Select(reportColumnGroup => reportColumnGroup.ReportColumns)
                            .SelectMany(reportColumns => reportColumns)
                            .Select(reportColumn => reportColumn.Column.Field));
                timesheetReports = timesheetReports
                    .GroupBy(groupExpression)
                    .Select(timesheetReport => (new ReportBuilder<TimesheetReportDto>(timesheetReport))
                        .BuildReportEntity(report));
            }
            else
            {
                timesheetReports = timesheetReports
                    .Select(timesheetReport => (new ReportBuilder<TimesheetReportDto>(new[] { timesheetReport }))
                        .BuildReportEntity(report));
            }

            // Apply post filtering and paging
            timesheetReports = timesheetReports
                .ConditionalWhere(() => timesheetPayload.TotalHours.HasValue,
                    userTimesheet => userTimesheet.TotalHours.Equals(timesheetPayload.TotalHours.Value));
            var dataCount = timesheetReports.Count();
            timesheetReports = timesheetReports
                .ApplyPaging(paging);

            return new GenerateReportResponseDto()
            {
                Entities = timesheetReports.ToList(),
                TotalCount = dataCount
            };
        }
    }
}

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

            IEnumerable<TimesheetReportResponseDto> timesheetReports = generatedReport.Entities
                .Select(timesheetReport => (TimesheetReportResponseDto)ConvertToEntity<TimesheetReportResponseDto>(timesheetReport));

            return timesheetReports.ConvertReportToDataTable(report);
        }

        public override async Task<GenerateReportResponseDto> GenerateAsync(
            dynamic payload,
            ReportDetailsDto report,
            Paging paging)
        {
            TimesheetReportDto timesheetPayload = ConvertToEntity<TimesheetReportDto>(payload);
            var userPayload = ReportConverter.ConvertToUserReport(timesheetPayload);
            var userCriteria = ReportConverter.CreateReportDbRequest(userPayload);
            var userReponse = new ServiceCollectionResponse<UserDto>();
            if (userCriteria != null)
            {
                userReponse = await _apiUsersService.GetEntitiesAsync(
                    new DbRequest<UsersCriteria>(userCriteria),
                    ApiRequester.Admin);
                if (userReponse.IsSuccessful && userReponse.Data.Any())
                    timesheetPayload.UserIds = userReponse.Data.Select(user => user.Id);
                else
                    return new GenerateReportResponseDto();
            }

            var projectRequest = new ProjectsCriteria();
            var projectResponse = new ServiceCollectionResponse<ProjectDto>();
            if (!timesheetPayload.ProjectNames.IsNullOrEmpty())
            {
                projectRequest = new ProjectsCriteria() { Ids = timesheetPayload.ProjectNames };
                projectResponse = await _apiProjectService.GetEntitiesAsync(
                    new DbRequest<ProjectsCriteria>(projectRequest),
                    ApiRequester.Admin);
                var taskIds = new List<Guid>();
                if (!timesheetPayload.TaskNames.IsNullOrEmpty())
                    taskIds = new List<Guid>(timesheetPayload.TaskNames);

                foreach (var project in projectResponse.Data)
                    taskIds.AddRange(GetTasks(project.Tasks).Select(task => task.Id).ToArray());
                if (!taskIds.Any()) taskIds.Add(Guid.Empty);

                timesheetPayload.TaskIds = taskIds.Distinct();
            }

            // Get Timesheets via Request Query
            var timesheetCriteria = ReportConverter.CreateReportDbRequest(timesheetPayload);
            var request = new DbRequest<TimesheetsCriteria>(timesheetCriteria);
            request.Criteria.TaskIds = timesheetPayload.TaskIds;

            var timesheetResponse = await _apiTimesheetService.GetTimesheetReportsAsync(request);
            if (!timesheetResponse.IsSuccessful)
                throw new Exception(Resource.GetString(CoreResource.RetrieveAllErrorModule, "timesheets"));

            //  Retrieve Data
            var timesheetReports = timesheetResponse.Data.AsQueryable();
            if (userCriteria == null)
            {
                // Get Users via Timesheet User Ids
                userCriteria = new UsersCriteria()
                {
                    Ids = timesheetResponse.Data
                        .Select(timesheet => timesheet.UserId.Value)
                        .Distinct()
                        .AsEnumerable()
                };

                userReponse = await _apiUsersService.GetEntitiesAsync(
                    new DbRequest<UsersCriteria>(userCriteria),
                    ApiRequester.Admin);
            }
            if (projectResponse.Data.IsNullOrEmpty())
            {
                projectRequest = new ProjectsCriteria()
                {
                    TaskIds = timesheetReports
                        .Select(report => report.TaskId.Value)
                        .Distinct()
                };
                projectResponse = await _apiProjectService.SearchProject(projectRequest);
                if (!projectResponse.IsSuccessful)
                    return new GenerateReportResponseDto();
            }

            var users = userReponse.Data;
            var projects = projectResponse.Data.Select(project => {
                var summary = _mapper.Map<ProjectSummaryDto>(project);
                summary.AllTasks = GetTasks(project.Tasks);

                return summary;
            });

            // Combine User and Timesheet
            foreach (var timesheetReport in timesheetReports)
            {
                var user = users.FirstOrDefault(user => user.Id.Equals(timesheetReport.UserId));
                if (user != null)
                    _mapper.Map(user, timesheetReport);

                if (!timesheetReport.TaskId.HasValue)
                    continue;

                var project = projects
                    .FirstOrDefault(project => project.AllTasks.Any(task => task.Id == timesheetReport.TaskId));
                if (project == null)
                    continue;

                _mapper.Map(project, timesheetReport);
                var task = project.AllTasks.FirstOrDefault(task => task.Id == timesheetReport.TaskId);
                if (task != null)
                    _mapper.Map(task, timesheetReport);
            }

            // Apply post filtering and paging
            timesheetReports = timesheetReports
                .ConditionalWhere(() => timesheetPayload.TotalHours.HasValue,
                    userTimesheet => userTimesheet.TotalHours.Equals(timesheetPayload.TotalHours.Value));
            var dataCount = timesheetReports.Count();

            var fields = new List<KeyValuePair<string, DataOperator>>();
            var groupFields = report.ReportRowGroups.Select(rowGroup => rowGroup.ReportColumn.Column.Field);
            fields.AddRange(groupFields
                .Select(groupField => new KeyValuePair<string, DataOperator>(groupField,DataOperator.Group)));
            fields.AddRange(report.ReportColumnGroups
                .SelectMany(columnGroup => columnGroup.ReportColumns)
                .Where(reportColumn => !groupFields.Contains(reportColumn.Column.Field))
                .Select(reportColumn => new KeyValuePair<string, DataOperator>(
                    reportColumn.Column.Field, reportColumn.Operator)));

            timesheetReports = GroupReport(fields, timesheetReports)
                .AsQueryable();

            //            timesheetReports = timesheetReports
            //                .ApplyPaging(paging);

            return new GenerateReportResponseDto()
            {
                Entities = timesheetReports.ToList(),
                TotalCount = dataCount
            };
        }

        IEnumerable<ProjectTaskDto> GetTasks(IEnumerable<ProjectTaskDto> tasks)
        {
            var allTasks = new List<ProjectTaskDto>();
            allTasks.AddRange(tasks);
            var tasksWithSubTasks = tasks.Where(task => task.Tasks != null && task.Tasks.Count() > 0);
            foreach (var task in tasksWithSubTasks)
                allTasks.AddRange(GetTasks(task.Tasks));
            return allTasks;
        }
    }
}

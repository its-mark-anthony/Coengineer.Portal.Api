using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public class TimesheetReportGenerate : ReportGenerateBase<ReportTimesheetRequestDto, ReportTimesheetResponseDto>, IReportGenerate
    {
        private readonly IUserService _usersService;
        private readonly IProjectService _projectService;
        private readonly ITaskService _taskService;
        private readonly ITimeoffService _timeoffService;
        private readonly ITimesheetService _timesheetService;

        private readonly ReportGenerateModel _timesheetReportModel;

        public TimesheetReportGenerate(
            IServiceProvider serviceProvider,
            ReportDetailsDto reportDetails,
            ReportGenerateRequestDto reportRequest)
            : base(serviceProvider, reportDetails, reportRequest)
        {
            _timesheetReportModel = new ReportGenerateModel();

            _usersService = serviceProvider.GetService(typeof(IUserService)) as IUserService;
            _projectService = serviceProvider.GetService(typeof(IProjectService)) as IProjectService;
            _taskService = serviceProvider.GetService(typeof(ITaskService)) as ITaskService;
            _timeoffService = serviceProvider.GetService(typeof(ITimeoffService)) as ITimeoffService;
            _timesheetService = serviceProvider.GetService(typeof(ITimesheetService)) as ITimesheetService;
        }

        public async Task BuildHeaderAsync()
        {
            // TODO(apascual): Add the settings of header here, this could be use by others file format
        }

        public async Task BuildContentAsync()
        {
            await Task.Run(() =>
            {
                // Get all taskids if project is provided
                var taskIds = new List<Guid>();
                if (!ReportRequest.ProjectIds.IsNullOrEmpty())
                {
                    var taskIdRequest = new ProjectTaskIdRequestDto() { ProjectIds = ReportRequest.ProjectIds.ToList() };
                    var tasksResponse = _taskService.GetTaskIdsByProjects(taskIdRequest);
                    taskIds = tasksResponse.Result.Data?.Ids;
                }

                // Get timesheets based on provided criteria
                var timesheetCriteria = new TimesheetsCriteriaDto()
                {
                    DateFrom = ReportRequest.DateRange?.StartDate,
                    DateTo = ReportRequest.DateRange?.EndDate,
                    UserIds = ReportRequest.UserIds,
                    TaskIds = taskIds,
                    Statuses = new List<ApprovalStatus>() { ApprovalStatus.Approved, ApprovalStatus.Drafted,
                        ApprovalStatus.WaitingForApproval, ApprovalStatus.Reopened }
                    //Paging = ReportPaging
                };
                var timesheetQuery = _timesheetService.GetTimesheetsAsync(timesheetCriteria);
                var timesheetResults = timesheetQuery.Result.Data;

                // Get project details of obtained timesheets
                var entryTaskIds = taskIds;
                if (ReportRequest.ProjectIds.IsNullOrEmpty())
                {
                    entryTaskIds = timesheetResults
                        ?.SelectMany(timesheet =>
                            timesheet.TimesheetDailies?.SelectMany(daily =>
                                daily.TimesheetEntries?.Where(entry => entry.TaskId.HasValue)?.Select(entry => entry.TaskId.Value)))
                        ?.Distinct()
                        .ToList();
                }
                var projectCriteria = new ProjectsCriteriaDto()
                {
                    Ids = ReportRequest.ProjectIds.IsNullOrEmpty() ? null : ReportRequest.ProjectIds.ToList(),
                    TaskIds = ReportRequest.ProjectIds.IsNullOrEmpty() ? entryTaskIds : null,
                    ShowAllProjects = true
                };
                var projectQuery = _projectService.GetProjectsAsync(projectCriteria);
                var projectResults = projectQuery.Result.Data;

                // Get timeoffs based on user provided items
                var entryUserIds = ReportRequest.UserIds;
                if (ReportRequest.UserIds.IsNullOrEmpty())
                {
                    entryUserIds = timesheetResults?.Select(timesheet => timesheet.UserId).Distinct().ToList();
                }
                var timeoffCriteria = new TimeoffsCriteriaDto()
                {
                    DateFrom = ReportRequest.DateRange?.StartDate,
                    DateTo = ReportRequest.DateRange?.EndDate,
                    UserIds = entryUserIds,
                    Statuses = new List<ApprovalStatus>() { ApprovalStatus.Approved }
                };
                var timeoffQuery = _timeoffService.SearchTimeoffsAsync(timeoffCriteria);
                var timeoffResults = timeoffQuery.Result.Data;

                // Get user details for the timesheet entries
                var userCriteria = new UsersCriteriaDto() { Ids = entryUserIds.ToList() };
                var userQuery = _usersService.GetUsersAsync(userCriteria);
                var userResults = userQuery.Result.Data;

                // Build data information based on given query
                var flatReportRecords = GenerateReportResponse(userResults, projectResults, timeoffResults, timesheetResults);
                var groupedReportRecords = GenerateGroupRecords(flatReportRecords);
                _timesheetReportModel.UpdateDataRecords(groupedReportRecords, timesheetQuery.Result.TotalCount);
            });
        }

        public async Task BuildFooterAsync()
        {
            // TODO(apascual): Add the settings of header here, this could be use by others file format
        }

        public ReportDetailsDto GetReportDetails()
        {
            return ReportDetails;
        }

        public ReportGenerateModel GetReportGenerateModel()
        {
            return _timesheetReportModel;
        }

        public DataTable GetReportDataTable()
        {
            return GenerateDataTable(_timesheetReportModel.DataRecords as IEnumerable<ReportTimesheetResponseDto>);
        }

        public IEnumerable<DataTable> GetReportDataTables()
        {
            var timesheetReport = new List<DataTable>();
            timesheetReport.Add(GenerateDataTable(_timesheetReportModel.DataRecords as IEnumerable<ReportTimesheetResponseDto>));
            return timesheetReport;
        }

        public async Task<string> GetReportGenerateHtml()
        {
            return string.Empty;
        }

        private List<ReportTimesheetResponseDto> GenerateReportResponse(
            List<UserDto> users, List<ProjectDto> projects,
            List<TimeoffDto> timeoffs, List<TimesheetDto> timesheets)
        {
            if (timesheets.IsNullOrEmpty()) { return null; }
            var timesheetReports = new List<ReportTimesheetResponseDto>();

            timesheets.ForEach(timesheet =>
            {
                var associatedUser = users?.Find(user => user.Id == timesheet.UserId);

                timesheet.TimesheetDailies?.ToList().ForEach(daily =>
                {
                    if (daily.TimesheetEntries.IsNullOrEmpty()) return;

                    var associatedTimeoffs = timeoffs?.FindAll(timeoff => 
                        timeoff.DateEntry.Equals(daily.DateEntry) &&
                        timeoff.UserId.Equals(timesheet.UserId));
                    var standardWorkHoursPerDay = CalculateStandardWorkHoursPerDay(associatedTimeoffs);

                    daily.TimesheetEntries?.ToList().ForEach(entry =>
                    {
                        // Find the associated project on the task entry
                        ProjectDto project = null;
                        string taskName = string.Empty;

                        if (!projects.IsNullOrEmpty())
                        {
                            foreach (var projectRecord in projects)
                            {
                                var propertyList = TreeUtility.FindAllAscendants(
                                                new List<string>(),
                                                source => source.Name,
                                                projectRecord.Budgets.ToList(),
                                                source => source.Budgets,
                                                source => source.TaskId == entry.TaskId);
                                if (!propertyList.IsNullOrEmpty())
                                {
                                    project = projectRecord;
                                    taskName = string.Join(" - ", propertyList);
                                    break;
                                }
                            }
                        }
                        if (project ==null) { return; }

                        // Assign the item records
                        var timesheetReport = new ReportTimesheetResponseDto
                        {
                            ProjectName = project?.Name,

                            UserFullName = associatedUser?.FullName,
                            UserEmail = associatedUser?.Email,
                            UserEmployeeId = associatedUser?.EmployeeId,
                            UserMobilePhone = associatedUser?.MobilePhone,

                            TimesheetDateEntry = daily.DateEntry,
                            TimesheetTimeIn = entry.TimeIn,
                            TimesheetTimeOut = entry.TimeOut,
                            TimesheetTaskName = taskName,
                            TimesheetComment = entry.Comment,
                            TimesheetBillableHours = entry.BillingType == BillingType.Billable ? entry.Hours : 0,
                            TimesheetNonBillableHours = entry.BillingType == BillingType.NonBillable ? entry.Hours : 0,
                            TimesheetLeaveHours = associatedTimeoffs.IsNullOrEmpty() ?
                                0.0M : 
                                associatedTimeoffs?.Select(timeoff => timeoff.DurationInHours).Sum()
                        };
                        timesheetReport.TimesheetWorkHours = timesheetReport.TimesheetBillableHours +
                            timesheetReport.TimesheetNonBillableHours;

                        timesheetReport.TimesheetTotalHours = timesheetReport.TimesheetWorkHours +
                            timesheetReport.TimesheetLeaveHours;

                        // Standard work hours calculation
                        var timeOffInLieu = associatedTimeoffs.IsNullOrEmpty() ?
                                0.0M :
                                (decimal)associatedTimeoffs
                                ?.Where(timeoff => timeoff.Type == TimeoffType.TimeOffInLieu)
                                ?.Select(timeoff => timeoff.DurationInHours)
                                .Sum();

                        // Utilisation calculation
                        var utilisation = Math.Min(
                            (decimal)(timesheetReport.TimesheetBillableHours / standardWorkHoursPerDay) * 100, 
                            100);
                        timesheetReport.TimesheetUtilisation = Math.Max(utilisation, 0.0M);

                        timesheetReports.Add(timesheetReport);
                    });
                });
            });
            return timesheetReports;
        }

        private decimal CalculateStandardWorkHoursPerDay(List<TimeoffDto> timeoffs)
        {
            if (timeoffs.IsNullOrEmpty()) 
                return GlobalConstants.StandardWorkHours;

            var consideredLeaveHours = timeoffs
                .Where(timeoff => timeoff.Type != TimeoffType.TimeOffInLieu)
                .Select(timeoff => timeoff.DurationInHours)
                .Sum();

            return GlobalConstants.StandardWorkHours - consideredLeaveHours;
        }
    }
}

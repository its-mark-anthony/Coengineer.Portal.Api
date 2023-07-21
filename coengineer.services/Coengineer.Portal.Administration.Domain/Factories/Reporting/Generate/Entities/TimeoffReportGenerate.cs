using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public class TimeoffReportGenerate : ReportGenerateBase<ReportTimeoffRequestDto, ReportTimeoffResponseDto>, IReportGenerate
    {
        private readonly IUserService _usersService;
        private readonly ITimeoffService _timeoffService;

        private readonly ReportGenerateModel _timeoffReportModel;

        public TimeoffReportGenerate(
            IServiceProvider serviceProvider,
            ReportDetailsDto reportDetails,
            ReportGenerateRequestDto reportRequest)
            : base(serviceProvider, reportDetails, reportRequest)
        {
            _timeoffReportModel = new ReportGenerateModel();

            _usersService = serviceProvider.GetService(typeof(IUserService)) as IUserService;
            _timeoffService = serviceProvider.GetService(typeof(ITimeoffService)) as ITimeoffService;
        }

        public async Task BuildHeaderAsync()
        {
            // TODO(apascual): Add the settings of header here, this could be use by others file format
        }

        public async Task BuildContentAsync()
        {
            // Get timeoffs based on provided criteria
            var timeoffCriteria = new TimeoffsCriteriaDto()
            {
                UserIds = ReportRequest.UserIds,
                DateFrom = ReportRequest.DateRange?.StartDate,
                DateTo = ReportRequest.DateRange?.EndDate,
                Ranges = ReportRequest.DayTypes,
                Types = ReportRequest.Types,
                Statuses = ReportRequest.Statuses ?? new List<ApprovalStatus> { ApprovalStatus.Approved },
                //Paging = ReportPaging
            };
            var timeoffQuery = _timeoffService.SearchTimeoffsAsync(timeoffCriteria);
            var timeoffResults = timeoffQuery.Result.Data;

            // Get users based on timeoffs data
            var entryUserIds = ReportRequest.UserIds;
            if (ReportRequest.UserIds.IsNullOrEmpty())
            {
                entryUserIds = timeoffResults
                    ?.Select(timeoff => timeoff.UserId)?.ToList();
            }
            var userCriteria = new UsersCriteriaDto() { Ids = entryUserIds.ToList() };
            var userQuery = _usersService.GetUsersAsync(userCriteria);
            var userResults = userQuery.Result.Data;

            // Build data information based on given query
            var flatReportRecords = GenerateReportResponse(userResults, timeoffResults);
            var groupedReportRecords = GenerateGroupRecords(flatReportRecords);
            _timeoffReportModel.UpdateDataRecords(groupedReportRecords, timeoffQuery.Result.TotalCount);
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
            return _timeoffReportModel;
        }

        public DataTable GetReportDataTable()
        {
            return GenerateDataTable(_timeoffReportModel.DataRecords as IEnumerable<ReportTimeoffResponseDto>);
        }

        public IEnumerable<DataTable> GetReportDataTables()
        {
            var timeoffReport = new List<DataTable>();
            timeoffReport.Add(GenerateDataTable(_timeoffReportModel.DataRecords as IEnumerable<ReportTimeoffResponseDto>));
            return timeoffReport;
        }

        public async Task<string> GetReportGenerateHtml()
        {
            return string.Empty;
        }

        private List<ReportTimeoffResponseDto> GenerateReportResponse(
            List<UserDto> users, List<TimeoffDto> timeoffs)
        {
            if (timeoffs.IsNullOrEmpty()) { return null; }
            var timeoffReports = new List<ReportTimeoffResponseDto>();

            timeoffs.ForEach(timeoff =>
            {
                // Find the associated user from timeoff
                var associatedUser = users?.Find(user => user.Id == timeoff.UserId);
                if (associatedUser == null) { return; }

                // Create timeoff reports
                var timeoffReport = new ReportTimeoffResponseDto()
                {
                    UserFullName = associatedUser?.FullName,
                    UserEmail = associatedUser?.Email,
                    UserEmployeeId = associatedUser?.EmployeeId,
                    UserMobilePhone = associatedUser?.MobilePhone,

                    TimeoffType = timeoff.Type,
                    TimeoffDayRange = timeoff.Range,
                    TimeoffDateEntry = timeoff.DateEntry,
                    TimeoffDuration = timeoff.DurationInHours,
                    TimeoffComment = timeoff.Comment
                };
                timeoffReports.Add(timeoffReport);
            });
            return timeoffReports;
        }
    }
}

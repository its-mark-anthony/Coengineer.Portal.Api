using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiTimesheetService : IApiClientBase
    {
        Task<Response<List<TimesheetDto>>> GetUserTimesheetsAsync(TimesheetsCriteriaDto criteria);

        Task<Response<List<TimesheetDto>>> GetAllTimesheetsAsync(
            TimesheetsCriteriaDto request,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<TimesheetDto>> GetTimesheetAsync(
            Guid id,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<TimesheetDto>> GetTimesheetByDateAsync(
            string date);

        Task<Response<TimesheetDto>> GetUserTimesheetWeekRangeAsync(
            Guid userId,
            string date);

        Task<Response<TimesheetDto>> SaveTimesheetAsync(
            TimesheetSaveDto payload,
            ApiRequester requester = ApiRequester.Secured);

        // TODO: Remove the pagination in overdue criteria including the possible request from client side
        // We need to limit the Client side to what kind of request they could create.
        // Also create another function to separate the obtainment of Others overdue
        Task<Response<List<TimesheetOverdueDto>>> GetAllTimesheetOverdueAsync(
            TimesheetOverduesCriteriaDto request,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<TimesheetDto>> CloneTimesheetAsync(
            Guid id,
            string dateString);

        Task<IEnumerable<Guid>> GetUserValidTimeoffIds(
            IEnumerable<Guid> userIds);

        Task<Response<List<TimesheetStatusDto>>> GetTimesheetStatusMonthAsync(
            TimesheetStatusCriteriaDto criteria);

        Task<Response<WeekRangeDateDto>> GetWeekDateCoverage(string date);

        Task<Response<List<TimesheetDto>>> GetGenerateReportTimesheetAsync(ReportGenerateTimesheetCriteriaDto criteria);
    }
}

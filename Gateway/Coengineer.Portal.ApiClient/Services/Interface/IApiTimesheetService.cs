using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiTimesheetService
    {
        Task<Response<List<TimesheetDto>>> GetAllTimesheetsAsync(
            TimesheetsCriteria request,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<TimesheetDetailsDto>> GetTimesheetAsync(
            Guid id,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<TimesheetDetailsDto>> GetTimesheetByDateAsync(
            string date);

        Task<Response<TimesheetDetailsDto>> GetUserTimesheetWeekRangeAsync(
            Guid userId,
            string date);

        Task<Response<TimesheetDetailsDto>> SaveTimesheetAsync(
            TimesheetSaveDto payload,
            ApiRequester requester = ApiRequester.Secured);

        // TODO: Remove the pagination in overdue criteria including the possible request from client side
        // We need to limit the Client side to what kind of request they could create.
        // Also create another function to separate the obtainment of Others overdue
        Task<Response<List<TimesheetDto>>> GetAllTimesheetOverdueAsync(
            TimesheetOverduesCriteriaDto request,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<List<TimesheetReportResponseDto>>> GetTimesheetReportsAsync(
            TimesheetsCriteria request);

        Task<Response<TimesheetDetailsDto>> CloneTimesheetAsync(
            Guid id,
            string dateString);

        Task<IEnumerable<Guid>> GetUserValidTimeoffIds(
            IEnumerable<Guid> userIds);
    }
}

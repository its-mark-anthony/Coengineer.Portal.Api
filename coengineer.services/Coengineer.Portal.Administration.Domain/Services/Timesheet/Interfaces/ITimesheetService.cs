using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface ITimesheetService : IEntityServiceBase
    {
        Task<Response<List<TimesheetDto>>> GetUserTimesheetsAsync(TimesheetsCriteriaDto criteria);

        Task<Response<TimesheetDto>> GetTimesheetAsync(Guid id, EntityRetrievalOptionDto option = null);

        Task<Response<List<TimesheetDto>>> GetTimesheetsAsync(
            TimesheetsCriteriaDto criteria);

        Task<Response<TimesheetDto>> GetUserTimesheetByDateAsync(
            string date,
            Guid? userId = null);

        Task<Response<TimesheetDto>> CloneTimesheetAsync(
            Guid id,
            string dateString);

        Task<Response<TimesheetDto>> SaveTimesheetAsync(
            TimesheetSaveDto payload);

        Task<Response<List<TimesheetOverdueDto>>> GetOverdueTimesheetAsync(
            TimesheetOverduesCriteriaDto criteria);

        Task<Response<List<TimesheetStatusDto>>> GetTimesheetStatusMonthAsync(
            TimesheetStatusCriteriaDto criteria);

        Task<Response<WeekRangeDateDto>> GetWeekDateCoverage(string date);

        Task<Response<List<TimesheetDto>>> GetGenerateReportTimesheetAsync(ReportGenerateTimesheetCriteriaDto criteria);
    }
}

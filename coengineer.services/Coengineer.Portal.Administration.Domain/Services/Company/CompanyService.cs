using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.PublicDates;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Nager.Date;
using NodaTime.TimeZones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public class CompanyService(
        AdministrationDbContext context,
        IMapper mapper,
        ILogger<CompanyService> logger,
        IDateOperation dateOperation,

        ICompanySettingQuery companySettingQuery,
        ICompanyHolidayQuery companyHolidayQuery,

        ICompanySettingUpdateCommand updateSettingCommand)
                : EntityServiceBase<AdministrationDbContext>(context, context.UserContext, mapper, logger), ICompanyService
    {
        private readonly IDateOperation dateOperation = dateOperation;

        private readonly ICompanySettingQuery _companySettingQuery = companySettingQuery;
        private readonly ICompanyHolidayQuery _companyHolidayQuery = companyHolidayQuery;

        private readonly ICompanySettingUpdateCommand _updateSettingCommand = updateSettingCommand;

        // TODO (JES): Added ID in parameter for future reference
        public async Task<Response<List<HolidayDto>>> GetHolidaysAsync(Guid id)
        {
            var timeZone = UserContext.TimeZone;
            if (string.IsNullOrWhiteSpace(timeZone))
                timeZone = ApiConstants.DefaultTimeZone;

            var zoneLocation = TzdbDateTimeZoneSource.Default.ZoneLocations
                .FirstOrDefault(location => location.ZoneId.Equals(timeZone));
            if (zoneLocation == null)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(AdministrationResource.ZoneLocationNotFound, timeZone)
                };
                return Response<List<HolidayDto>>.BadRequestError(error);
            }
            // TODO (Elliot): Add Convertion of ZoneId (zoneLocation.ZoneId) to County Code (Ex: AUS-NSW for Australia/Sydney)
            var publicHolidays = await dateOperation.GetGlobalPublicHolidaysAsync(
                DateTimeOffset.UtcNow.Year, zoneLocation.CountryCode, ApiConstants.DefaultCountyCode);
            var holidayList = publicHolidays
                .GroupBy(holiday => holiday.Date)
                .Select(holidayGroup => new HolidayDto()
                {
                    Date = NodatimeUtility.ConvertDateTimeToInstant(holidayGroup.Key),
                    Name = string.Join(", ", holidayGroup.Select(holiday => holiday.LocalName)),
                    Type = HolidayType.Public
                }).ToList();

            // Get Company Holidays
            var companyHolidayResponse = await GetCompanyHolidaysAsync();
            if (companyHolidayResponse.Succeeded)
            {
                var companyHoliday = companyHolidayResponse.Data.Select(companyHoliday => new HolidayDto
                {
                    Date = companyHoliday.Date,
                    Name = companyHoliday.Description,
                    Type = HolidayType.Observance
                });
                if (companyHoliday.Any())
                    holidayList.AddRange(companyHoliday);
            }

            return Response<List<HolidayDto>>.Success(holidayList, holidayList.Count);
        }

        public async Task<Response<List<CompanyHolidayDto>>> GetCompanyHolidaysAsync(Guid? companyId = null)
        {
            try
            {
                companyId ??= UserContext.CompanyId;
                var companyHolidays = await _companyHolidayQuery
                    .GetQuery(new CompanyHolidayListCriteria() { CompanyId = companyId })
                    .ToListAsync();
                var totalCount = _companyHolidayQuery.GetTotalCount();
                return Response<List<CompanyHolidayDto>>.Success(companyHolidays, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<CompanyHolidayDto>>.BadRequestError(
                    $"Error while retrieving company holidays.");
            }
        }

        public async Task<Response<List<SettingCategoryDto>>> GetCompanySettingsAsync()
        {
            try
            {
                var companyId = UserContext.CompanyId;
                if (companyId == Guid.Empty)
                    return Response<List<SettingCategoryDto>>.Success(new List<SettingCategoryDto>());

                var companyCoreSettings = await _companySettingQuery
                    .GetQuery(new CompanyCoreSettingListCriteria { CompanyId = UserContext.CompanyId} )
                    .ToListAsync();
                var totalCount = _companySettingQuery.GetTotalCount();
                return Response<List<SettingCategoryDto>>.Success(companyCoreSettings, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<SettingCategoryDto>>.BadRequestError(
                    $"Error while retrieving company setting category list");
            }
        }

        public async Task<Response<List<SettingCategoryDto>>> UpdateCompanySettingsAsync(
            Guid settingId,
            SettingUpdateDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<List<SettingCategoryDto>>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var companyId = UserContext.CompanyId;
                if (companyId == Guid.Empty)
                    return Response<List<SettingCategoryDto>>.Success(new List<SettingCategoryDto>());

                await _updateSettingCommand.ExecuteAsync(new CompanySettingUpdateCommandModel()
                {
                    SettingId = settingId,
                    CompanyId = UserContext.CompanyId,
                    Value = payload.Value
                });
                var entityResult = _updateSettingCommand.GetResult();

                return await GetCompanySettingsAsync();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<SettingCategoryDto>>.BadRequestError(
                    $"Error while updating company Setting with id: {settingId}.");
            }
        }
    }
}

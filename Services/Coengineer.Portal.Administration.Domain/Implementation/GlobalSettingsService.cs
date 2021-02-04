using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Nager.Date;
using NodaTime.TimeZones;

namespace Coengineer.Portal.Administration.Domain
{
    public class GlobalSettingsService : 
        EntityServiceBase<
            AdministrationDbContext,
            GeneralSetting,
            GeneralSettingsDto,
            GeneralSettingsDto,
            GeneralSettingsCreateDto,
            GeneralSettingsUpdateDto,
            GeneralSettingsCriteria>, IGlobalSettingsService
    {
        public GlobalSettingsService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper) { }

        public override async Task<ServiceEntityResponse<GeneralSettingsDto>> GetEntityAsync(Guid id)
        {
            var request = new DbRequest<GeneralSettingsCriteria>(new GeneralSettingsCriteria()
            {
                Id = id,
                IncludeOptions = true,
                SortOptions = true,
                SortSettings = true,
            });

            var query = new GetGeneralSettingsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<GeneralSettingsDto>(error);
            }

            var result = Mapper.Map<GeneralSettingsDto>(response.Result.FirstOrDefault());
            return ResponseEntity(result);
        }

        public override async Task<ServiceCollectionResponse<GeneralSettingsDto>> GetEntitiesAsync(
            DbRequest<GeneralSettingsCriteria> request)
        {
            request.Criteria.IncludeOptions = true;
            request.Criteria.SortOptions = true;
            request.Criteria.SortSettings = true;

            var query = new GetGeneralSettingsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<GeneralSettingsDto>(error);
            }

            var result = Mapper.Map<List<GeneralSettingsDto>>(response.Result);
            return ResponseCollection(result, result.Count);
        }

        public async Task<ServiceCollectionResponse<HolidayDto>> GetHolidaysAsync()
        {
            var loggedUser = UserContext.GetInstance();
            var timeZone = loggedUser.TimeZone;
            if (string.IsNullOrWhiteSpace(timeZone))
                timeZone = ApiConstants.DefaultTimeZone;

            var zoneLocation = TzdbDateTimeZoneSource.Default.ZoneLocations
                .FirstOrDefault(location => location.ZoneId.Equals(timeZone));
            if (zoneLocation == null)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(AdministrationResource.ZoneLocationNotFound, timeZone)
                };
                return ResponseCollectionError<HolidayDto>(error);
            }

            if (!Enum.TryParse<CountryCode>(zoneLocation.CountryCode, out var countryCodeEnum))
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(AdministrationResource.CountryNotFound, zoneLocation.CountryCode)
                };
                return ResponseCollectionError<HolidayDto>(error);
            }

            var yearToday = DateTimeOffset.UtcNow.Year;
            var publicHolidays = DateSystem.GetPublicHoliday(yearToday, countryCodeEnum);
            var holidayList = publicHolidays.Select(holiday => new HolidayDto()
            {
                Date = NodatimeUtility.ConvertDateTimeToInstant(holiday.Date),
                Name = holiday.Name,
                Type = (HolidayType)(int)holiday.Type
            }).ToList();

            return await Task.Run(() => ResponseCollection(holidayList, holidayList.Count));
        }
    }
}

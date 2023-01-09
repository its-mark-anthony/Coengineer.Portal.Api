using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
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
    public class CompanyService
        : EntityServiceBase<AdministrationDbContext>, ICompanyService
    {
        private readonly ICompanyListQuery _listingQuery;
        private readonly ICompanySettingQuery _companySettingQuery;
        private readonly ICompanyHolidayQuery _companyHolidayQuery;

        private readonly ICompanyCreateCommand _createCommand;
        private readonly ICompanySettingUpdateCommand _updateSettingCommand;

        public CompanyService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<CompanyService> logger,

            ICompanyListQuery listingQuery,
            ICompanySettingQuery companySettingQuery,
            ICompanyHolidayQuery companyHolidayQuery,

            ICompanyCreateCommand createCommand,
            ICompanySettingUpdateCommand updateSettingCommand)
            : base(context, context.UserContext, mapper, logger)
        {
            _listingQuery = listingQuery;
            _companySettingQuery = companySettingQuery;
            _companyHolidayQuery = companyHolidayQuery;

            _createCommand = createCommand;
            _updateSettingCommand = updateSettingCommand;
        }

        public async Task<Response<CompanyDetailsDto>> GetCompanyAsync(Guid id)
        {
            try
            {
                var company = await Task.Run(() => _listingQuery
                    .GetQuery(new CompaniesListCriteria() { Id = id }).FirstOrDefault());

                return Response<CompanyDetailsDto>.Success(company);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<CompanyDetailsDto>.BadRequestError(
                    $"Error while retrieving company with id {id}.");
            }
        }

        public async Task<Response<List<CompanyDto>>> GetCompaniesAsync(
            CompaniesCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<CompaniesListCriteria>(criteria);
                var companies = await Task.Run(() => _listingQuery
                    .GetQuery(listCriteria).ToList());
                var totalCount = _listingQuery.GetTotalCount();
                var companyList = companies.Cast<CompanyDto>().ToList();

                return Response<List<CompanyDto>>.Success(companyList, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<CompanyDto>>.BadRequestError(
                    $"Error while retrieving companies.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateEntityAsync(
            CompanyCreateDto createEntity)
        {
            try
            {
                var validationErrors = ValidateProperties(createEntity);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<CompanyCreateCommandModel>(createEntity);
                await _createCommand.ExecuteAsync(commandModel);

                var entityResult = _createCommand.GetResult();

                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating a new company.");
            }
        }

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

            if (!Enum.TryParse<CountryCode>(zoneLocation.CountryCode, out var countryCodeEnum))
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(AdministrationResource.CountryNotFound, zoneLocation.CountryCode)
                };
                return Response<List<HolidayDto>>.BadRequestError(error);
            }

            // TODO (Elliot): Add Convertion of ZoneId (zoneLocation.ZoneId) to County Code (Ex: AUS-NSW for Australia/Sydney)
            var yearToday = DateTimeOffset.UtcNow.Year;
            var countyCode = ApiConstants.DefaultCountyCode;
            var publicHolidays = DateSystem.GetPublicHolidays(yearToday, countryCodeEnum)
                .Where(holiday => holiday.Global || holiday.Counties.Contains(countyCode));
            var holidayList = publicHolidays
                .GroupBy(holiday => holiday.Date)
                .Select(holidayGroup => new HolidayDto()
                {
                    Date = NodatimeUtility.ConvertDateTimeToInstant(holidayGroup.Key),
                    Name = string.Join(", ",
                        holidayGroup.Select(holiday => holiday.Global ? holiday.LocalName : holiday.Name)),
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

            return await Task.Run(() => Response<List<HolidayDto>>.Success(holidayList, holidayList.Count));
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

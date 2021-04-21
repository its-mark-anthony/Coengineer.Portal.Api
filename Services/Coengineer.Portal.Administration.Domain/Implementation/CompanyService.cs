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

namespace Coengineer.Portal.Administration
{
    public class CompanyService
        : EntityServiceBase<AdministrationDbContext>, ICompanyService
    {
        public CompanyService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper) { }

        public async Task<Response<CompanyDetailsDto>> GetEntityAsync(Guid id)
        {
            var request = new Request<CompaniesCriteria>(new CompaniesCriteria()
            {
                Id = id,
                IncludeSettings = true,
                SortSettings = true
            });
            var query = new GetCompaniesQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.RetrieveByIdError, id)
                };
                return Response<CompanyDetailsDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<CompanyDetailsDto>(response.Data.FirstOrDefault());
            return Response<CompanyDetailsDto>.Success(mappedEntity);
        }

        public async Task<Response<List<CompanyDto>>> GetEntitiesAsync(
            Request<CompaniesCriteria> request)
        {
            var query = new GetCompaniesQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<List<CompanyDto>>.BadRequestError(error);
            }

            var mappedEntities = Mapper.Map<List<CompanyDto>>(response.Data);
            return Response<List<CompanyDto>>.Success(mappedEntities, response.TotalCount);
        }

        public async Task<Response<CompanyDetailsDto>> CreateEntityAsync(
            CompanyCreateDto createEntity)
        {
            var validationErrors = ValidateProperties(createEntity);
            if (!validationErrors.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.UnprocessableEntityError)
                };
                return Response<CompanyDetailsDto>.UnprocessableEntityError(error);
            }

            var createPayload = Mapper.Map<Company>(createEntity);
            var createRequest = new CreateEntitiesCommand<Company>(DbContext, createPayload);
            var createResult = await createRequest.ExecuteAsync();
            if (createResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.CreateEntityError)
                };
                return Response<CompanyDetailsDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<CompanyDetailsDto>(createResult.Data.FirstOrDefault());
            var userSettingCategories = CreateDefaultCompanySettings(mappedEntity.Id);
            if (!userSettingCategories.Result.IsSuccessful)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.CreateEntityError)
                };
                return Response<CompanyDetailsDto>.BadRequestError(error);
            }

            var mappedSettingCategories = Mapper.Map<List<SettingCategoryDto>>(
                userSettingCategories.Result.Data
                    .Select(userSettingCategory => userSettingCategory.SettingCategory)
                    .ToList());
            mappedEntity.SettingCategories = mappedSettingCategories;

            return Response<CompanyDetailsDto>.Success(mappedEntity);
        }

        // TODO (JES): Added ID in parameter for future reference
        public async Task<Response<List<HolidayDto>>> GetHolidaysAsync(Guid id)
        {
            var loggedUser = UserContext.GetInstance();
            var timeZone = loggedUser.TimeZone;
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
            var publicHolidays = DateSystem.GetPublicHoliday(yearToday, countryCodeEnum)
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

            return await Task.Run(() => Response<List<HolidayDto>>.Success(holidayList, holidayList.Count));
        }

        public async Task<Response<List<SettingCategoryDto>>> GetCompanySettingsAsync(
            Guid id,
            Request<CompanySettingsCriteria> request)
        {
            request.Criteria.CompanyId = id;
            request.Criteria.SortSettings = true;

            var query = new GetCompanySettingCatalogsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<List<SettingCategoryDto>>.BadRequestError(error);
            }

            var mappedEntities = Mapper.Map<List<SettingCategoryDto>>(response.Data);
            return Response<List<SettingCategoryDto>>.Success(mappedEntities, response.TotalCount);
        }

        public async Task<Response<List<SettingCategoryDto>>> UpdateCompanySettingsAsync(
            Guid id,
            SettingCategoriesUpdateDto payload)
        {
            var request = new Request<CompaniesCriteria>(new CompaniesCriteria() { Id = id, IncludeSettings = true });
            var query = new GetCompaniesQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<List<SettingCategoryDto>>.BadRequestError(error);
            }

            if (response.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.UnprocessableEntityError)
                };
                return Response<List<SettingCategoryDto>>.UnprocessableEntityError(error);
            }

            var company = response.Data.FirstOrDefault();
            foreach (var companySetting in company.CompanySettingCategories)
                companySetting.SettingCategory = null;

            var deleteCommand = new DeleteEntitiesCommand<CompanySettingCategory>(DbContext, company.CompanySettingCategories.ToArray());
            var deleteResponse = await deleteCommand.ExecuteAsync();
            if (deleteResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = deleteResponse.ErrorMessage
                };
                return Response<List<SettingCategoryDto>>.BadRequestError(error);
            }

            var categoryOrder = 0;
            var settingCategories = new List<SettingCategoryDto>();
            foreach (var settingCategory in payload.SettingCategories)
            {
                var entity = Mapper.Map<SettingCategory>(settingCategory);

                entity.DisplayOrder = ++categoryOrder;
                var settingOrder = 0;
                foreach (var setting in entity.Settings)
                    setting.DisplayOrder = ++settingOrder;

                var companySettingCategory = new CompanySettingCategory() { SettingCategory = entity, CompanyId = id };
                var createCommand = new CreateEntitiesCommand<CompanySettingCategory>(DbContext, companySettingCategory);
                var createResponse = await createCommand.ExecuteAsync();
                if (createResponse.Failed)
                {
                    var error = new Error()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = createResponse.ErrorMessage
                    };
                    return Response<List<SettingCategoryDto>>.BadRequestError(error);
                }

                var categories = createResponse.Data.Select(companySettingCategory => companySettingCategory.SettingCategory);
                var entities = Mapper.Map<List<SettingCategoryDto>>(categories);
                settingCategories.AddRange(entities);
            }

            return Response<List<SettingCategoryDto>>.Success(settingCategories, settingCategories.Count);
        }

        private async Task<Response<List<CompanySettingCategory>>> CreateDefaultCompanySettings(Guid companyId)
        {
            // TODO: Improve this implementation, it shouldn't be statically declared in the class.
            var companySettingCategory = new CompanySettingCategory()
            {
                CompanyId = companyId,
                SettingCategory = new SettingCategory()
                {
                    DisplayOrder = 1,
                    Name = "Timesheet Settings",
                    Description = "Settings related to timesheet entry",
                    Settings = new List<Setting>()
                    {
                        new Setting()
                        {
                            DisplayOrder = 1,
                            Code = SettingConstants.CompanyTimesheetOverdueStatus,
                            Name = "Timesheet Overdue Offset Days",
                            Description = "Offset days past the timesheet week to consider a timesheet as overdued",
                            Type = DataType.Numeric,
                            Value = "0"
                        },
                        new Setting()
                        {
                            DisplayOrder = 2,
                            Code = SettingConstants.CompanyTimesheetWeekSundayStart,
                            Name = "Start Week as Sunday",
                            Description = "Sets Sunday as the first day of the week",
                            Type = DataType.Boolean,
                            Value = false.ToString()
                        },
                        new Setting()
                        {
                            DisplayOrder = 3,
                            Code = SettingConstants.CompanyTimesheet24HourFormat,
                            Name = "Use 24 Hours Format",
                            Description = "Uses 24 hours format",
                            Type = DataType.Boolean,
                            Value = false.ToString()
                        },
                        new Setting()
                        {
                            DisplayOrder = 4,
                            Code = SettingConstants.CompanyTimesheetIncompleteTimeWarning,
                            Name = "Incomplete Timesheet Total Hours Warning",
                            Description = "Warns user when submitting a timesheet with less that the required total hours per week",
                            Type = DataType.Boolean,
                            Value = false.ToString()
                        }
                    }
                }
            };

            var command = new CreateEntitiesCommand<CompanySettingCategory>(DbContext, companySettingCategory);
            var response = await command.ExecuteAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<List<CompanySettingCategory>>.BadRequestError(error);
            }

            var entities = response.Data.ToList();
            return Response<List<CompanySettingCategory>>.Success(entities, response.TotalCount);
        }
    }
}

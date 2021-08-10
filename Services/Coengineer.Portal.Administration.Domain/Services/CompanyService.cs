using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Nager.Date;
using NodaTime.TimeZones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration
{
    public class CompanyService
        : EntityServiceBase<AdministrationDbContext>, ICompanyService
    {
        public CompanyService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper) { }

        public async Task<Response<CompanyDetailsDto>> GetCompanyAsync(Guid id)
        {
            var request = new Request<CompaniesCriteria>(new CompaniesCriteria()
            {
                Id = id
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

        public async Task<Response<List<CompanyDto>>> GetCompaniesAsync(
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
            await CreateCompanySettingsAsync(mappedEntity.Id);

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

        public async Task<Response<List<SettingCategoryDto>>> GetCompanySettingsAsync()
        {
            var companyId = UserContext.GetInstance().CompanyId;
            if (companyId == null)
                return Response<List<SettingCategoryDto>>.Success(new List<SettingCategoryDto>());

            var companySettingsQuery = new GetCompanySettingCategoriesQuery(DbContext,
                new Request<CompanySettingCategoriesCriteria>(new CompanySettingCategoriesCriteria()
                {
                    CompanyId = UserContext.GetInstance().CompanyId
                }));
            var companySettingsResponse = await companySettingsQuery.ExecuteQueryAsync();
            if (companySettingsResponse.Failed)
            {
                return Response<List<SettingCategoryDto>>.BadRequestError(new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = companySettingsResponse.ErrorMessage
                });
            }

            var companySettingCategories = companySettingsResponse.Data;
            var coreSettingsQuery = new GetCoreSettingCategoriesQuery(DbContext,
                new Request<CoreSettingsCriteria>(new CoreSettingsCriteria()
                {
                    EntityType = ModuleCode.Company,
                    SettingIds = companySettingCategories.Select(entity => entity.CoreSettingId).ToList()
                }));
            var coreSettingsResponse = await coreSettingsQuery.ExecuteQueryAsync();
            if (coreSettingsResponse.Failed)
            {
                return Response<List<SettingCategoryDto>>.BadRequestError(new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = coreSettingsResponse.ErrorMessage
                });
            }

            var settingCategories = Mapper.Map<List<SettingCategoryDto>>(coreSettingsResponse.Data);
            foreach (var settingCategory in settingCategories)
            {
                foreach(var setting in settingCategory.Settings)
                {
                    setting.Value = companySettingCategories
                        .FirstOrDefault(entity => entity.CoreSettingId.Equals(setting.Id))?.Value;
                }
            }

            return Response<List<SettingCategoryDto>>.Success(settingCategories, settingCategories.Count);
        }

        public async Task<Response<List<SettingCategoryDto>>> UpdateCompanySettingsAsync(
            Guid settingId,
            SettingUpdateDto payload)
        {
            var companyId = UserContext.GetInstance().CompanyId;
            if (companyId == null)
                return Response<List<SettingCategoryDto>>.Success(new List<SettingCategoryDto>());

            var query = new GetCompanySettingCategoriesQuery(DbContext,
                new Request<CompanySettingCategoriesCriteria>(new CompanySettingCategoriesCriteria()
                {
                    CompanyId = companyId,
                    CoreSettingId = settingId
                }));
            var queryResponse = await query.ExecuteQueryAsync();
            if (queryResponse.Failed)
            {
                return Response<List<SettingCategoryDto>>.BadRequestError(new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResponse.ErrorMessage
                });
            }
            if (queryResponse.Data.IsNullOrEmpty())
            {
                return Response<List<SettingCategoryDto>>.UnprocessableEntityError(new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString("No settings with core setting id {0} exist in company {1}", settingId, companyId)
                });
            }

            var updateEntity = queryResponse.Data.FirstOrDefault();
            updateEntity.Value = payload.Value;
            var command = new UpdateEntitiesCommand<CompanySettingCategory>(DbContext, updateEntity);
            var commandResponse = await command.ExecuteAsync();
            if (commandResponse.Failed)
            {
                return Response<List<SettingCategoryDto>>.BadRequestError(new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = commandResponse.ErrorMessage
                });
            }

            return await GetCompanySettingsAsync();
        }

        private async Task CreateCompanySettingsAsync(Guid companyId)
        {
            var query = new GetCoreSettingCategoriesQuery(DbContext,
                new Request<CoreSettingsCriteria>(new CoreSettingsCriteria()
                {
                    EntityType = ModuleCode.Company
                }));
            var queryResponse = await query.ExecuteQueryAsync();
            if (queryResponse.Failed)
                return;

            var createEntities = new List<CompanySettingCategory>();
            foreach(var setting in queryResponse.Data.SelectMany(a => a.CoreSettings))
            {
                createEntities.Add(new CompanySettingCategory()
                {
                    CompanyId = companyId,
                    CoreSettingId = setting.Id,
                    Value = SettingValueUtility.Instance().GetDefaultValue(setting.Type)
                });
            }

            var command = new CreateEntitiesCommand<CompanySettingCategory>(DbContext, createEntities.ToArray());
            await command.ExecuteAsync();
        }
    }
}

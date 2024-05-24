using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

using AutoMapper;

using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.PublicDates;
using Coengineer.Portal.Shared;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using NodaTime.TimeZones;

namespace Coengineer.Portal.Administration.Domain
{
    public class CompanyService(
        AdministrationDbContext context,
        IMapper mapper,
        ILogger<CompanyService> logger,
        IDateOperation dateOperation,
        IAttachmentService attachmentService,

        ICompanySettingQuery companySettingQuery,
        ICompanyHolidayQuery companyHolidayQuery,
        ICompanySettingUpdateCommand updateSettingCommand,

        ISettingCompanyQuery settingCompanyQuery,
        ISettingCompanySaveCommand settingCompanySaveCommand,

        IClientQuery clientQuery,
        IClientCreateCommand clientCreateCommand,
        IClientUpdateCommand clientUpdateCommand,
        IClientDeleteCommand clientDeleteCommand)
        : EntityServiceBase<AdministrationDbContext>(context, context.UserContext, mapper, logger), ICompanyService
    {
        private readonly IDateOperation dateOperation = dateOperation;
        private readonly IAttachmentService attachmentService = attachmentService;

        private readonly ICompanySettingQuery _companySettingQuery = companySettingQuery;
        private readonly ICompanyHolidayQuery _companyHolidayQuery = companyHolidayQuery;

        private readonly ICompanySettingUpdateCommand _updateSettingCommand = updateSettingCommand;

        private readonly ISettingCompanyQuery settingCompanyQuery = settingCompanyQuery;
        private readonly ISettingCompanySaveCommand settingCompanySaveCommand = settingCompanySaveCommand;

        private readonly IClientQuery clientQuery = clientQuery;
        private readonly IClientCreateCommand clientCreateCommand = clientCreateCommand;
        private readonly IClientUpdateCommand clientUpdateCommand = clientUpdateCommand;
        private readonly IClientDeleteCommand clientDeleteCommand = clientDeleteCommand;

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

        #region Company Management
        /// <inheritdoc/>
        public async Task<Response<CompanySettingGeneralDto>> GetCompanySettingGeneralAsync(Guid id)
        {
            try
            {
                var setting = await settingCompanyQuery
                    .GetQuery(new GeneralSettingCompanyCriteria { CompanyId = id })
                    .FirstOrDefaultAsync();

                setting ??= new SettingCompanyDto
                {
                    Key = ApiConstants.SettingCompanyGeneral,
                    Value = SettingCompanyRefDto.Default
                };

                var generalSetting = new CompanySettingGeneralDto
                {
                    TimeHourFormatType = setting.Value.TimeHourFormatType,
                    TimesheetOverdueScheduleType = setting.Value.TimesheetOverdueScheduleType,
                    InvoiceUserIds = setting.Value.InvoiceUserIds,
                    CompanyName = setting.Value.CompanyName,
                    CurrencyId = setting.Value.CurrencyId,
                };
                return Response<CompanySettingGeneralDto>.Success(generalSetting);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error on getting company general settings.");
                return Response<CompanySettingGeneralDto>.BadRequestError(
                    $"Error on getting company general settings.");
            }
        }

        /// <inheritdoc/>
        public async Task<Response<IdResponseDto>> PatchCompanySettingGeneralAsync(Guid id, CompanySettingGeneralPatchDto payload)
        {
            try
            {
                var setting = await settingCompanyQuery
                    .GetQuery(new GeneralSettingCompanyCriteria { CompanyId = id })
                    .FirstOrDefaultAsync();
                setting ??= new SettingCompanyDto
                {
                    Key = ApiConstants.SettingCompanyGeneral,
                    Value = SettingCompanyRefDto.Default
                };

                var updatedRecord = Mapper.Map(payload, setting.Value);
                await settingCompanySaveCommand.ExecuteAsync(new SettingCompanySaveCommandModel
                {
                    CompanyId = UserContext.CompanyId,
                    Key = ApiConstants.SettingCompanyGeneral,
                    Value = updatedRecord
                });

                return Response<IdResponseDto>.Success(new IdResponseDto { Id = UserContext.CompanyId });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error on patching company general settings with id: {CompanyId}", UserContext.CompanyId);
                return Response<IdResponseDto>.BadRequestError($"Error while patching company general settings.");
            }
        }

        /// <inheritdoc/>
        public async Task<Response<CompanySettingThemeDto>> GetCompanySettingThemeAsync(Guid id)
        {
            try
            {
                var setting = await settingCompanyQuery
                    .GetQuery(new GeneralSettingCompanyCriteria { CompanyId = id })
                    .FirstOrDefaultAsync();
                setting ??= new SettingCompanyDto
                {
                    Key = ApiConstants.SettingCompanyGeneral,
                    Value = SettingCompanyRefDto.Default
                };

                var generalSetting = new CompanySettingThemeDto
                {
                    ThemeType = setting.Value.ThemeType,
                    InvoiceTemplateColor = setting.Value.InvoiceTemplateColor,
                };
                return Response<CompanySettingThemeDto>.Success(generalSetting);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error on getting company theme settings.");
                return Response<CompanySettingThemeDto>.BadRequestError(
                    $"Error on getting company theme settings.");
            }
        }

        /// <inheritdoc/>
        public async Task<Response<IdResponseDto>> PatchCompanySettingThemeAsync(Guid id, CompanySettingThemePatchDto payload)
        {
            try
            {
                var setting = await settingCompanyQuery
                    .GetQuery(new GeneralSettingCompanyCriteria { CompanyId = id })
                    .FirstOrDefaultAsync();
                setting ??= new SettingCompanyDto
                {
                    Key = ApiConstants.SettingCompanyGeneral,
                    Value = SettingCompanyRefDto.Default
                };

                var updatedRecord = Mapper.Map(payload, setting.Value);
                await settingCompanySaveCommand.ExecuteAsync(new SettingCompanySaveCommandModel
                {
                    CompanyId = UserContext.CompanyId,
                    Key = ApiConstants.SettingCompanyGeneral,
                    Value = updatedRecord
                });

                return Response<IdResponseDto>.Success(new IdResponseDto { Id = UserContext.CompanyId });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error on patching company theme settings with id: {CompanyId}", UserContext.CompanyId);
                return Response<IdResponseDto>.BadRequestError($"Error while patching company theme settings.");
            }
        }
        #endregion

        #region Company Setting Logo
        /// <inheritdoc/>
        public async Task<Response<AttachmentDto>> GetCompanySettingLogoAsync(Guid id)
        {
            try
            {
                var setting = await settingCompanyQuery
                    .GetQuery(new GeneralSettingCompanyCriteria { CompanyId = id })
                    .FirstOrDefaultAsync();

                setting ??= new SettingCompanyDto
                {
                    Key = ApiConstants.SettingCompanyGeneral,
                    Value = SettingCompanyRefDto.Default
                };

                if (setting.Value.LogoAttachmentId.HasValue)
                    return await attachmentService.GetAttachmentAsync(setting.Value.LogoAttachmentId.Value);

                return Response<AttachmentDto>.Success(new AttachmentDto());
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<AttachmentDto>.BadRequestError(
                    $"Error while retrieving company logo.");
            }
        }

        /// <inheritdoc/>
        public async Task<Response<IdResponseDto>> UploadCompanySettingLogoAsync(Guid id, AttachmentRequestDto payload)
        {
            try
            {
                var setting = await settingCompanyQuery
                    .GetQuery(new GeneralSettingCompanyCriteria { CompanyId = id })
                    .FirstOrDefaultAsync();

                setting ??= new SettingCompanyDto
                {
                    Key = ApiConstants.SettingCompanyGeneral,
                    Value = SettingCompanyRefDto.Default
                };

                if (setting.Value.LogoAttachmentId.HasValue)
                    await attachmentService.DeleteAttachmentAsync(setting.Value.LogoAttachmentId.Value);

                var result = await attachmentService.UploadAttachmentAsync(new AttachmentUploadDto
                {
                    EntityId = UserContext.CompanyId,
                    EntityType = AttachmentEntityType.CompanyLogo,
                    Content = payload.HasContent ?
                                Convert.FromBase64String(payload.Base64Contents) : null,
                    SavedFileName = CommonUtility.AddTimeStamp(payload.FileName),
                    FileName = payload.FileName
                });

                if (result.Succeeded)
                {
                    setting.Value.LogoAttachmentId = result.Data.Id;
                    var commandModel = new SettingCompanySaveCommandModel
                    {
                        CompanyId = UserContext.CompanyId,
                        Key = ApiConstants.SettingCompanyGeneral,
                        Value = setting.Value
                    };
                    await settingCompanySaveCommand.ExecuteAsync(commandModel);

                    var entityResult = settingCompanySaveCommand.GetResult();
                    return Response<IdResponseDto>.Success(entityResult);
                }

                return Response<IdResponseDto>.Error(HttpStatusCode.BadRequest,
                    result.Errors.ToArray());
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while saving company logo.");
            }
        }

        /// <inheritdoc/>
        public async Task<Response<IdResponseDto>> RemoveCompanySettingLogoAsync(Guid id)
        {
            try
            {
                var setting = await settingCompanyQuery
                    .GetQuery(new GeneralSettingCompanyCriteria { CompanyId = id })
                    .FirstOrDefaultAsync();

                setting ??= new SettingCompanyDto
                {
                    Key = ApiConstants.SettingCompanyGeneral,
                    Value = SettingCompanyRefDto.Default
                };

                if (setting.Value.LogoAttachmentId.HasValue)
                    await attachmentService.DeleteAttachmentAsync(setting.Value.LogoAttachmentId.Value);

                return Response<IdResponseDto>.Success(new IdResponseDto { Id = setting.Value.LogoAttachmentId.Value });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while removing company logo.");
            }
        }
        #endregion

        #region Company Clients
        /// <inheritdoc/>
        public async Task<Response<List<ClientDto>>> GetCompanyClientsAsync(Guid id, ClientsCriteriaDto criteria)
        {
            try
            {
                var queryCriteria = Mapper.Map<ClientQueryCriteria>(criteria);
                queryCriteria.CompanyId = id;

                var clients = await clientQuery
                    .GetQuery(queryCriteria)
                    .ToListAsync();
                var totalCount = clientQuery.GetTotalCount();

                return Response<List<ClientDto>>.Success(clients, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error while retrieving clients.");
                return Response<List<ClientDto>>.BadRequestError(
                    $"Error while retrieving clients.");
            }
        }

        /// <inheritdoc/>
        public async Task<Response<ClientDto>> GetCompanyClientAsync(Guid id, Guid clientId)
        {
            try
            {
                var vendor = await clientQuery
                    .GetQuery(new ClientQueryCriteria() { Id = clientId, CompanyId = id, ShowAllByTenant = true })
                    .FirstOrDefaultAsync();
                if (vendor == null)
                {
                    return Response<ClientDto>.NotFoundError($"Client with id {clientId} does not exist.");
                }

                return Response<ClientDto>.Success(vendor);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error while retrieving client with id {id}.", clientId);
                return Response<ClientDto>.BadRequestError(
                    $"Error while retrieving client with id {clientId}.");
            }
        }

        /// <inheritdoc/>
        public async Task<Response<IdResponseDto>> CreateCompanyClientAsync(Guid id, ClientCreateDto createPayload)
        {
            try
            {
                var commandModel = Mapper.Map<ClientCreateCommandModel>(createPayload);
                commandModel.CompanyId = id;

                await clientCreateCommand.ExecuteAsync(commandModel);

                var entityResult = clientCreateCommand.GetResult();

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error while creating client.");
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating client.");
            }
        }

        /// <inheritdoc/>
        public async Task<Response<IdResponseDto>> UpdateCompanyClientAsync(Guid id, Guid clientId, ClientUpdateDto updatePayload)
        {
            try
            {
                var commandModel = Mapper.Map<ClientUpdateCommandModel>(updatePayload);
                commandModel.ClientId = clientId;
                commandModel.CompanyId = id;

                await clientUpdateCommand.ExecuteAsync(commandModel);

                var entityResult = clientUpdateCommand.GetResult();

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error while updating client with id: {clientId}.");
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating client.");
            }
        }

        /// <inheritdoc/>
        public async Task<Response<IdResponseDto>> DeleteCompanyClientAsync(Guid id, Guid clientId)
        {
            try
            {
                await clientDeleteCommand.ExecuteAsync(new() { ClientId = clientId, CompanyId = id });

                var entityResult = clientDeleteCommand.GetResult();

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = clientId });
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error while deleting client with id: {clientId}.");
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while deleting client.");
            }
        }
        #endregion
    }
}

using System;
using System.Net;
using System.Threading.Tasks;

using AutoMapper;

using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Administration.Domain
{
    public class SettingService(
        AdministrationDbContext context,
        IMapper mapper,
        ILogger<SettingService> logger,
        IAttachmentService attachmentService,

        ISettingUserQuery settingUserQuery,
        ISettingCompanyQuery settingCompanyQuery,

        ISettingUserSaveCommand settingUserSaveCommand,
        ISettingCompanySaveCommand settingCompanySaveCommand)
                : EntityServiceBase<AdministrationDbContext>(context, context.UserContext, mapper, logger), ISettingService
    {
        private readonly ISettingUserQuery _settingUserQuery = settingUserQuery;
        private readonly ISettingCompanyQuery _settingCompanyQuery = settingCompanyQuery;

        private readonly ISettingUserSaveCommand _settingUserSaveCommand = settingUserSaveCommand;
        private readonly ISettingCompanySaveCommand _settingCompanySaveCommand = settingCompanySaveCommand;
        private readonly IAttachmentService _attachmentService = attachmentService;

        public async Task<Response<SettingUserDto>> GetUserSettingAsync()
        {
            try
            {
                var setting = await _settingUserQuery
                    .GetQuery(new SettingUserCriteria { UserId = UserContext.UserId })
                    .FirstOrDefaultAsync();

                setting ??= new SettingUserDto
                { 
                    Key = ApiConstants.SettingUserGeneral,
                    Value = SettingUserRefDto.Default
                };

                return Response<SettingUserDto>.Success(setting);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<SettingUserDto>.BadRequestError(
                    $"Error while retrieving user settings.");
            }
        }

        public async Task<Response<SettingCompanyDto>> GetCompanySettingAsync()
        {
            try
            {
                var setting = await _settingCompanyQuery
                    .GetQuery(new GeneralSettingCompanyCriteria { CompanyId = UserContext.CompanyId })
                    .FirstOrDefaultAsync();

                setting ??= new SettingCompanyDto
                {
                    Key = ApiConstants.SettingCompanyGeneral,
                    Value = SettingCompanyRefDto.Default
                };

                return Response<SettingCompanyDto>.Success(setting);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<SettingCompanyDto>.BadRequestError(
                    $"Error while retrieving company settings.");
            }
        }

        public async Task<Response<IdResponseDto>> PatchUserSettingAsync(SettingUserPatchDto payload)
        {
            try
            {
                var settingResponse = await GetUserSettingAsync();
                if (!settingResponse.Succeeded)
                {
                    return Response<IdResponseDto>.BadRequestError(settingResponse.Errors.ToArray());
                }
                var setting = settingResponse.Data;

                if (setting.Id == Guid.Empty)
                {
                    // Create
                    var commandModel = new SettingUserSaveCommandModel
                    {
                        UserId = UserContext.UserId,
                        Key = ApiConstants.SettingUserGeneral,
                        Value = payload.Value
                    };
                    await _settingUserSaveCommand.ExecuteAsync(commandModel);

                    var entityResult = _settingCompanySaveCommand.GetResult();
                    return Response<IdResponseDto>.Success(entityResult);
                }
                else
                {
                    // Save
                    return await ApplyPatchAsync<SettingUser>(setting.Id, payload);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while saving user settings.");
            }
        }

        public async Task<Response<IdResponseDto>> PatchCompanySettingAsync(SettingCompanyPatchDto payload)
        {
            try
            {
                var settingResponse = await GetCompanySettingAsync();
                if (!settingResponse.Succeeded)
                {
                    return Response<IdResponseDto>.BadRequestError(settingResponse.Errors.ToArray());
                }
                var setting = settingResponse.Data;

                if (setting.Id == Guid.Empty)
                {
                    // Create
                    var commandModel = new SettingCompanySaveCommandModel
                    {
                        CompanyId = UserContext.CompanyId,
                        Key = ApiConstants.SettingCompanyGeneral,
                        Value = payload.Value
                    };
                    await _settingCompanySaveCommand.ExecuteAsync(commandModel);

                    var entityResult = _settingCompanySaveCommand.GetResult();
                    return Response<IdResponseDto>.Success(entityResult);
                }
                else
                {
                    // Save
                    return await ApplyPatchAsync<SettingCompany>(setting.Id, payload);
                }

            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while saving company settings.");
            }
        }

        public async Task<Response<AttachmentDto>> GetCompanySettingLogoAsync()
        {
            try
            {
                var setting = await _settingCompanyQuery
                    .GetQuery(new GeneralSettingCompanyCriteria { CompanyId = UserContext.CompanyId })
                    .FirstOrDefaultAsync();

                setting ??= new SettingCompanyDto
                {
                    Key = ApiConstants.SettingCompanyGeneral,
                    Value = SettingCompanyRefDto.Default
                };

                if (setting.Value.LogoAttachmentId.HasValue)
                    return await _attachmentService.GetAttachmentAsync(setting.Value.LogoAttachmentId.Value);

                return Response<AttachmentDto>.Success(new AttachmentDto());
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<AttachmentDto>.BadRequestError(
                    $"Error while retrieving company logo.");
            }
        }

        public async Task<Response<IdResponseDto>> UploadCompanySettingLogoAsync(AttachmentRequestDto payload)
        {
            try
            {
                var setting = await _settingCompanyQuery
                    .GetQuery(new GeneralSettingCompanyCriteria { CompanyId = UserContext.CompanyId })
                    .FirstOrDefaultAsync();

                setting ??= new SettingCompanyDto
                {
                    Key = ApiConstants.SettingCompanyGeneral,
                    Value = SettingCompanyRefDto.Default
                };

                if (setting.Value.LogoAttachmentId.HasValue)
                    await _attachmentService.DeleteAttachmentAsync(setting.Value.LogoAttachmentId.Value);

                var result = await _attachmentService.UploadAttachmentAsync(new AttachmentUploadDto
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
                    await _settingCompanySaveCommand.ExecuteAsync(commandModel);

                    var entityResult = _settingCompanySaveCommand.GetResult();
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

        public async Task<Response<IdResponseDto>> RemoveCompanySettingLogoAsync()
        {
            try
            {
                var setting = await _settingCompanyQuery
                    .GetQuery(new GeneralSettingCompanyCriteria { CompanyId = UserContext.CompanyId })
                    .FirstOrDefaultAsync();

                setting ??= new SettingCompanyDto
                {
                    Key = ApiConstants.SettingCompanyGeneral,
                    Value = SettingCompanyRefDto.Default
                };

                if (setting.Value.LogoAttachmentId.HasValue)
                    await _attachmentService.DeleteAttachmentAsync(setting.Value.LogoAttachmentId.Value);

                return Response<IdResponseDto>.Success(new IdResponseDto { Id = setting.Value.LogoAttachmentId.Value });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while removing company logo.");
            }
        }
    }
}

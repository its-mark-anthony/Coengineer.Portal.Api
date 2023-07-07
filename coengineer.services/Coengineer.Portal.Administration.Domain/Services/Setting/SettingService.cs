using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public class SettingService
        : EntityServiceBase<AdministrationDbContext>, ISettingService
    {
        private readonly ISettingUserQuery _settingUserQuery;
        private readonly ISettingCompanyQuery _settingCompanyQuery;

        private readonly ISettingUserSaveCommand _settingUserSaveCommand;
        private readonly ISettingCompanySaveCommand _settingCompanySaveCommand;

        public SettingService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<SettingService> logger,

            ISettingUserQuery settingUserQuery,
            ISettingCompanyQuery settingCompanyQuery,

            ISettingUserSaveCommand settingUserSaveCommand,
            ISettingCompanySaveCommand settingCompanySaveCommand)
            : base(context, context.UserContext, mapper, logger)
        {
            _settingUserQuery = settingUserQuery;
            _settingCompanyQuery = settingCompanyQuery;

            _settingUserSaveCommand = settingUserSaveCommand;
            _settingCompanySaveCommand = settingCompanySaveCommand;
        }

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
    }
}

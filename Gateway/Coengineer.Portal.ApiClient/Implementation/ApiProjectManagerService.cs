using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiProjectManagerService
        : ApiClientFactoryBase<ProjectManagerDto,
            ProjectManagerDetailsDto,
            ProjectManagerCreateDto,
            ProjectManagerUpdateDto>, IApiProjectManagerService
    {
        private readonly IApiUserService _apiUserService;
        private readonly ILogger<ApiProjectManagerService> _logger;

        public ApiProjectManagerService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiProjectManagerService> logger,
            IApiUserService apiUserService) :
                base(httpClient, httpClientOptions, logger, apiConfig.ProjectUrl, ApiConstants.ApiRouteProjectManagers)
        {
            _logger = logger;
            _apiUserService = apiUserService;
        }

        public override async Task<ServiceEntityResponse<ProjectManagerDetailsDto>> GetEntityAsync(Guid id, ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var baseResponse = await base.GetEntityAsync(id, requester);
                if (!baseResponse.IsSuccessful || baseResponse.Data == null)
                    return baseResponse;

                var userResponse = await _apiUserService.GetEntityAsync(baseResponse.Data.UserId, ApiRequester.Admin);
                if (userResponse.IsSuccessful && userResponse.Data != null)
                {
                    baseResponse.Data.User = userResponse.Data;
                    baseResponse.Data.UserFullName = $"{ userResponse.Data.FirstName } { userResponse.Data.LastName }";
                }

                return baseResponse;
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectManagerDetailsDto>(exception.Message);
            }
        }

        public override async Task<ServiceCollectionResponse<ProjectManagerDto>> GetEntitiesAsync(DbRequest request, ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var baseResponse = await base.GetEntitiesAsync(request, requester);
                if (!baseResponse.IsSuccessful || baseResponse.Data == null || baseResponse.Data.Count == 0)
                    return baseResponse;

                var userIds = baseResponse.Data.Select(projectManager => projectManager.UserId).Distinct();
                var builder = new ExpressionQueryBuilder()
                    .AddOperator(ExpressionConstants.OrOperator);
                foreach (var userId in userIds)
                {
                    builder.SetProperty(nameof(UserDto.Id), userId);
                }

                var userResponse = await _apiUserService.GetEntitiesAsync(new DbRequest(builder.BuildExpressionQuery(),
                    pageSize: ApiConstants.MaximumPageSize), ApiRequester.Admin);
                if (userResponse.IsSuccessful && userResponse.Data != null && userResponse.Data.Count != 0)
                {
                    foreach (var projectManager in baseResponse.Data)
                    {
                        var userData = userResponse.Data.FirstOrDefault(user => user.Id == projectManager.UserId);
                        projectManager.UserFullName = $"{ userData.FirstName } { userData.LastName }";
                    }
                }

                return baseResponse;
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ProjectManagerDto>(exception.Message);
            }
        }
    }
}

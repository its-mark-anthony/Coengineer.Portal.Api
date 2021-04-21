using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.Domain
{
    public class JobService
        : EntityServiceBase<AdministrationDbContext>, IJobService
    {
        private readonly IEnvironmentSettingsBase _environmentSettings;

        public JobService(
            AdministrationDbContext context,
            IMapper mapper,
            IEnvironmentSettingsBase environmentSettings)
            : base(context, mapper)
        {
            _environmentSettings = environmentSettings;
        }

        public async Task<Response<JobConnectionDto>> GetConnectionAsync()
        {
            var userContext = UserContext.GetInstance();

            var jobConnection = new JobConnectionDto()
            {
                Host = _environmentSettings.RabbitMqWebstompHost,
                RoutingHeaders = HexUtility.HexEncode($"{_environmentSettings.RabbitMqUser}.{_environmentSettings.RabbitMqPassword}"),
                ExchangeKey = ApiConstants.JobDefaultTopic,
                RoutingKey = JobUtility.GenerateRoutingKey(
                    _environmentSettings.RabbitMqWebstompRoutePrefix,
                    userContext.CompanyId?.ToString(),
                    _environmentSettings.RabbitMqWebstompSalt),
                Expiry = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow).Plus(Duration.FromDays(1))
            };

            return await Task.Run(() => Response<JobConnectionDto>.Success(jobConnection));
        }

        public async Task<Response<List<JobDto>>> GetEntitiesAsync(
            Request<JobsCriteria> request)
        {
            var queryRequest = new GetJobsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<List<JobDto>>.BadRequestError(error);
            }

            var mappedEntities = Mapper.Map<List<JobDto>>(queryResult.Data);
            return Response<List<JobDto>>.Success(mappedEntities, queryResult.TotalCount);
        }
    }
}

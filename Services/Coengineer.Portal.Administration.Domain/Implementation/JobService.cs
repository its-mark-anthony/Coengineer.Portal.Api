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
        : EntityServiceBase<AdministrationDbContext,
            Job,
            JobDto,
            JobDto,
            JobSaveDto,
            JobSaveDto,
            JobsCriteria>, IJobService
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

        public async Task<ServiceEntityResponse<JobConnectionDto>> GetConnectionAsync()
        {
            var userContext = UserContext.GetInstance();

            var jobConnection = new JobConnectionDto()
            {
                Host = _environmentSettings.RabbitMqHost,
                ExchangeKey = JobUtility.GenerateJobExchange(_environmentSettings.RabbitMqExchange),
                DestinationQueue = JobUtility.GenerateJobQueue(_environmentSettings.RabbitMqQueueName),
                DestinationKey = HexUtility.HexEncode($"{_environmentSettings.RabbitMqUser}.${_environmentSettings.RabbitMqPassword}"),
                DestinationRoute = JobUtility.GenerateRoutingKey(ApiConstants.JobPrefix, userContext.CompanyId?.ToString(), ApiConstants.JobSalt),
                Expiry = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow).Plus(Duration.FromDays(1))
            };

            return await Task.Run(() => ResponseEntity(jobConnection));
        }

        public override async Task<ServiceCollectionResponse<JobDto>> GetEntitiesAsync(
            DbRequest<JobsCriteria> request)
        {
            var queryRequest = new GetJobsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return ResponseCollectionError<JobDto>(error);
            }

            var mappedEntities = Mapper.Map<List<JobDto>>(queryResult.Result);
            return ResponseCollection(mappedEntities, queryResult.TotalCount);
        }
    }
}

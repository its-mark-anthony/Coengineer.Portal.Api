using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Config;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NodaTime;

namespace Coengineer.Portal.Administration.Domain
{
    public class JobService
        : EntityServiceBase<AdministrationDbContext>, IJobService
    {
        private readonly IMicroserviceSecrets _environmentSettings;
        private readonly IJobListQuery _jobsQuery;
        private readonly IJobSaveCommand _jobSaveCommand;

        public JobService(
            AdministrationDbContext context,
            ILogger<JobService> logger,
            IMapper mapper,
            IMicroserviceSecrets environmentSettings,

            IJobListQuery jobsQuery,
            IJobSaveCommand jobSaveCommand)

            : base(context, context.UserContext, mapper, logger)
        {
            _environmentSettings = environmentSettings;

            _jobsQuery = jobsQuery;
            _jobSaveCommand = jobSaveCommand;
        }

        public async Task<Response<JobConnectionDto>> GetConnectionAsync()
        {
            var jobConnection = new JobConnectionDto()
            {
                Host = _environmentSettings.RabbitMqWebstompHost,
                RoutingHeaders = HexUtility.HexEncode($"{_environmentSettings.RabbitMqUser}.{_environmentSettings.RabbitMqPassword}"),
                ExchangeKey = ApiConstants.JobDefaultTopic,
                RoutingKey = JobUtility.GenerateRoutingKey(
                    _environmentSettings.RabbitMqWebstompRoutePrefix,
                    UserContext.CompanyId.ToString(),
                    _environmentSettings.RabbitMqWebstompSalt),
                Expiry = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow).Plus(Duration.FromDays(1))
            };

            return await Task.Run(() => Response<JobConnectionDto>.Success(jobConnection));
        }

        public async Task<Response<List<JobDto>>> GetJobsAsync(JobsCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<JobsListCriteria>(criteria);
                var jobs = await _jobsQuery
                    .GetQuery(listCriteria).ToListAsync();
                var totalCount = _jobsQuery.GetTotalCount();

                return Response<List<JobDto>>.Success(jobs, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<JobDto>>.BadRequestError(
                    $"Error while retrieving jobs.");
            }
        }

        public async Task<Response<JobDto>> SaveJobAsync(NotifyJobEvent eventPayload)
        {
            try
            {
                var commandModel = new JobSaveCommandModel
                {
                    JobId = eventPayload.Job.Id,
                    JobSave = eventPayload.Job,
                    CreationDate = eventPayload.CreationDate,
                };
                await _jobSaveCommand.ExecuteAsync(commandModel);
                var entityResult = _jobSaveCommand.GetResult();

                return Response<JobDto>.Success(entityResult);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<JobDto>.BadRequestError(
                    $"Error while saving a job");
            }
        }
    }
}
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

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
        public JobService(AdministrationDbContext context, IMapper mapper)
            : base(context, mapper) { }

        public async Task<ServiceEntityResponse<JobConnectionDto>> GetConnection()
        {
            throw new System.NotImplementedException();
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

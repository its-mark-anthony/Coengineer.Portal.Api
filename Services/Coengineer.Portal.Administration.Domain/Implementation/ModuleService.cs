using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration
{
    public class ModuleService
        : EntityServiceBase<AdministrationDbContext>, IModuleService
    {
        public ModuleService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper) { }

        public async Task<ServiceCollectionResponse<ModuleDto>> GetEntitiesAsync(
            DbRequest<ModulesCriteria> request)
        {
            var query = new GetModulesQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return ResponseCollectionError<ModuleDto>(error);
            }

            var mappedEntities = Mapper.Map<List<ModuleDto>>(response.Result);
            return ResponseCollection(mappedEntities, response.TotalCount);
        }

        public async Task<ServiceEntityResponse<ModuleDto>> GetModuleByCodeAsync(ModuleCode code)
        {
            var request = new DbRequest<ModulesCriteria>(new ModulesCriteria() { Code = code });
            var queryRequest = new GetModulesQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<ModuleDto>(error);
            }

            var module = queryResult.Result.FirstOrDefault();
            return ResponseEntity(Mapper.Map<ModuleDto>(module));
        }
    }
}

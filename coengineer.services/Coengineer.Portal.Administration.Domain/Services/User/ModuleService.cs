using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public class ModuleService
        : EntityServiceBase<AdministrationDbContext>, IModuleService
    {
        public ModuleService(
            AdministrationDbContext context,
            IMapper mapper)
            : base(context, context.UserContext, mapper) { }

        public async Task<Response<List<ModuleDto>>> GetModulesAsync(
            Request<ModulesCriteria> request)
        {
            var query = new GetModulesQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
                return Response<List<ModuleDto>>.DatabaseRequestError(response.ErrorMessage);
            
            var mappedEntities = ModuleMapping.MapToModuleDtoList(response.Data);
            return Response<List<ModuleDto>>.Success(mappedEntities, response.TotalCount);
        }

        public async Task<Response<ModuleDto>> GetModuleByCodeAsync(EntityType code)
        {
            var request = new Request<ModulesCriteria>(new ModulesCriteria() { Code = code });
            var queryRequest = new GetModulesQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<ModuleDto>.DatabaseRequestError(
                    Resource.GetString(CoreResource.DatabaseIssue));
            
            var module = queryResult.Data.FirstOrDefault();
            return Response<ModuleDto>.Success(ModuleMapping.MapToModuleDto(module));
        }
    }
}

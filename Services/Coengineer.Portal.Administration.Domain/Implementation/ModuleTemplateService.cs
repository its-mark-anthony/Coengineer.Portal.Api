using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration
{
    public class ModuleTemplateService
        : EntityServiceBase<AdministrationDbContext,
            ModuleTemplate,
            ModuleTemplateDto,
            ModuleTemplateDto,
            ModuleTemplateSaveDto,
            ModuleTemplateSaveDto,
            ModuleTemplatesCriteria>, IModuleTemplateService
    {
        public ModuleTemplateService(
            AdministrationDbContext context,
            IMapper mapper)
            : base(context, mapper) { }

        public override async Task<ServiceCollectionResponse<ModuleTemplateDto>> GetEntitiesAsync(
            DbRequest<ModuleTemplatesCriteria> request)
        {
            request.Criteria.IncludeModule = true;
            request.Criteria.IncludeColumns = true;
            request.Criteria.IncludeFilters = true;
            request.Criteria.SortTemplates = true;
            request.Criteria.SortColumns = true;
            request.Criteria.SortFilters = true;

            var query = new GetModuleTemplatesQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<ModuleTemplateDto>(error);
            }

            return ResponseCollection(Mapper.Map<List<ModuleTemplateDto>>(response.Result), response.TotalCount);
        }
    }
}

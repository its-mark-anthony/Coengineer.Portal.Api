using System;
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
        : EntityServiceBase<AdministrationDbContext,
            Module,
            ModuleDto,
            ModuleDto,
            ModuleCreateDto,
            ModuleUpdateDto>, IModuleService
    {
        private readonly AdministrationDbContext _context;
        private readonly IMapper _mapper;

        public ModuleService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceEntityResponse<ModuleDto>> GetModuleByCodeAsync(ModuleCode code)
        {
            try
            {
                var queryRequest = new GetModuleByCodeQuery(_context, code);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<ModuleDto>(error);
                }

                return ResponseEntity(_mapper.Map<ModuleDto>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ModuleDto>(error);
            }
        }
    }
}

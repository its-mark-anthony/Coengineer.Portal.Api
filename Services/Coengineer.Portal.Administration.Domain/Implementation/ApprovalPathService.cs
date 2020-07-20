using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Administration.DataLayer;

namespace Coengineer.Portal.Administration
{
    public class ApprovalPathService :
        EntityServiceBase<AdministrationDbContext,
            ApprovalPath,
            ApprovalPathDto,
            ApprovalPathDto,
            ApprovalPathSaveDto,
            ApprovalPathSaveDto>, IApprovalPathService
    {
        private readonly AdministrationDbContext _context;
        private readonly IMapper _mapper;

        public ApprovalPathService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceEntityResponse<ApprovalPathDto>> GetApprovalPathByUserModule(Guid userId, Guid moduleId)
        {
            try
            {
                var approverQuery = new GetApprovalPathOfUserQuery(_context, userId, moduleId);
                var approverResult = await approverQuery.ExecuteQueryAsync();
                if (approverResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<ApprovalPathDto>(error);
                }
                if (approverResult.Result == null)
                    return ResponseEntity<ApprovalPathDto>(null);

                return ResponseEntity(_mapper.Map<ApprovalPathDto>(approverResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ApprovalPathDto>(error);
            }
        }
    }
}

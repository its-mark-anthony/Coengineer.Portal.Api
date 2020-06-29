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
    public class ApprovalPathService : EntityService, IApprovalPathService
    {
        private readonly AdministrationDbContext _context;
        private readonly IMapper _mapper;

        public ApprovalPathService(AdministrationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceCollectionResponse<ApprovalPathDto>> GetAllApprovalPathsAsync(DbRequest request)
        {
            try
            {
                var queryRequest = new GetApprovalPathsQuery(_context, request);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseCollectionError<ApprovalPathDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<ApprovalPathDto>>(queryResult.Result), queryResult.TotalCount);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<ApprovalPathDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ApprovalPathDto>> GetApprovalPathAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetApprovalPathQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<ApprovalPathDto>(error);
                }

                return ResponseEntity(_mapper.Map<ApprovalPathDto>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ApprovalPathDto>(error);
            }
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

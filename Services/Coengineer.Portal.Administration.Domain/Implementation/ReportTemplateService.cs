using System;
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
    public class ReportTemplateService
        : EntityServiceBase<AdministrationDbContext,
            ReportTemplate,
            ReportTemplateDto,
            ReportTemplateDto,
            ReportTemplateSaveDto,
            ReportTemplateSaveDto>, IReportTemplateService
    {
        private readonly AdministrationDbContext _context;
        private readonly IMapper _mapper;

        public ReportTemplateService(
            AdministrationDbContext context,
            IMapper mapper)
            : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public override async Task<ServiceCollectionResponse<ReportTemplateDto>> GetEntitiesAsync(DbRequest request)
        {
            try
            {
                var query = new GetReportTemplatesQuery(_context, request);
                var response = await query.ExecuteQueryAsync();
                if (response.Failed)
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseCollectionError<ReportTemplateDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<ReportTemplateDto>>(response.Result), response.TotalCount);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<ReportTemplateDto>(error);
            }
        }
    }
}

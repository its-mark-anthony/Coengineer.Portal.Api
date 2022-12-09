using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.EngineeringDb.DataLayer;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.EngineeringDb.Domain
{
    public class IoListService
        : EntityServiceBase<EngineeringDbContext>, IIoListService
    {
        IIoListQuery _ioListQuery;
        public IoListService(
            EngineeringDbContext context,
            IMapper mapper,
            ILogger<IoListService> logger,
            IIoListQuery ioListQuery)
            : base(context, context.UserContext, mapper, logger)
        {
            _ioListQuery = ioListQuery;
        }

        public async Task<Response<List<IoListDto>>> GetIoListAsync(IoListCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<IoListCriteria>(criteria);
                var ioList = await Task.Run(() => _ioListQuery.GetQuery(listCriteria).ToListAsync());
                var totalCount = _ioListQuery.GetTotalCount();

                return Response<List<IoListDto>>.Success(ioList, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<IoListDto>>.BadRequestError(
                    $"Error while retrieving IO List.");
            }
        }
    }
}

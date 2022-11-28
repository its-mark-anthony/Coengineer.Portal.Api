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
    public class CableService
        : EntityServiceBase<EngineeringDbContext>, ICableService
    {
        ICableListQuery _cableListQuery;
        public CableService(
            EngineeringDbContext context,
            IMapper mapper,
            ILogger<CableService> logger, 
            ICableListQuery cableListQuery)
            : base(context, context.UserContext, mapper, logger)
        {
            _cableListQuery = cableListQuery;
        }

        public async Task<Response<List<CableDto>>> GetCablesAsync(CableCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<CableCriteria>(criteria);
                var cables = await _cableListQuery.GetQuery(listCriteria).ToListAsync();
                var totalCount = _cableListQuery.GetTotalCount();

                return Response<List<CableDto>>.Success(cables, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<CableDto>>.BadRequestError(
                    $"Error while retrieving cables.");
            }
        }
    }
}

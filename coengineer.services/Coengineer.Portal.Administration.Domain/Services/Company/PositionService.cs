using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Administration.Domain
{
    public class PositionService
        : EntityServiceBase<AdministrationDbContext>, IPositionService
    {
        private readonly IPositionListQuery _listQuery;

        public PositionService(
            AdministrationDbContext context,
            ILogger<PositionService> logger,
            IMapper mapper,
            IPositionListQuery listQuery)
            : base(context, context.UserContext, mapper, logger)
        {
            _listQuery = listQuery;
        }

        public async Task<Response<List<PositionDto>>> GetPositionsAsync(
            PositionsCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<PositionListCriteria>(criteria);
                var positions = await _listQuery
                    .GetQuery(listCriteria)
                    .ToListAsync();
                var totalCount = _listQuery.GetTotalCount();

                return Response<List<PositionDto>>.Success(positions, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<PositionDto>>.BadRequestError(
                    $"Error while retrieving positions.");
            }
        }
    }
}

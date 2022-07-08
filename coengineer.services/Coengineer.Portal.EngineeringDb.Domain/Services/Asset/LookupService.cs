using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.EngineeringDb.DataLayer;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;


namespace Coengineer.Portal.EngineeringDb.Domain
{
    public class LookupService
        : EntityServiceBase<EngineeringDbContext>, ILookupService
    {
        private readonly IAssetListQuery _assetListQuery;

        public LookupService(
            EngineeringDbContext context,
            IMapper mapper,
            ILogger<LookupService> logger,
            IAssetListQuery assetQuery)
            : base(context, context.UserContext, mapper, logger)
        {
            _assetListQuery = assetQuery;
        }

        public async Task<Response<List<DeviceDto>>> GetAssetsAsync()
        {
            try
            {
                var assetOptions = await _assetListQuery.GetQuery(new AssetCriteria()).ToListAsync();
                var totalCount = _assetListQuery.GetTotalCount();

                return Response<List<DeviceDto>>.Success(assetOptions, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<DeviceDto>>.BadRequestError(
                    $"Error while retrieving asset options.");
            }
        }
    }
}

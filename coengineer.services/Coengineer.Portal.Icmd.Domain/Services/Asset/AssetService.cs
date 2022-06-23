using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Icmd.DataLayer;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Icmd.Domain
{
    public class AssetService
        : EntityServiceBase<IcmdDbContext>, IAssetsService
    {
        private readonly IAssetsQuery _assetsQuery;

        public AssetService(
            IcmdDbContext context,
            IMapper mapper,
            ILogger<AssetService> logger,
            IAssetsQuery assetsQuery)
            : base(context, context.UserContext, mapper, logger)
        {
            _assetsQuery = assetsQuery;
        }

        public async Task<Response<List<DeviceDto>>> GetAssetsAsync(AssetCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<AssetCriteria>(criteria);
                var assets = await _assetsQuery.GetQuery(listCriteria).ToListAsync();
                var totalCount = _assetsQuery.GetTotalCount();

                return Response<List<DeviceDto>>.Success(assets, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<DeviceDto>>.BadRequestError(
                    $"Error while retrieving devices.");
            }
        }

        public async Task<Response<DeviceDto>> GetAssetAsync(Guid id)
        {
            try
            {
                var asset = await _assetsQuery
                    .GetQuery(new AssetCriteria() { Id = id, GetById = true })
                    .ToListAsync();

                var mappedEntity = asset.FirstOrDefault();
                return Response<DeviceDto>.Success(mappedEntity);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<DeviceDto>.BadRequestError(
                    $"Error while retrieving device with id {id}.");
            }
        }
    }
}

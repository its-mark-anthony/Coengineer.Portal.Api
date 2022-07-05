using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Icmd.DataLayer
{
    public interface IAssetListQuery :
        IDbQuery2<DeviceDto, AssetCriteria>
    { }

    public class AssetListQuery :
        DbQueryBase2<DeviceDto, AssetCriteria>,
        IAssetListQuery
    {
        public AssetListQuery(
            IcmdDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<DeviceDto> BuildQuery()
        {
            var context = (DbContext as IcmdDbContext);
            var query = context.Devices
                .Include(device => device.DeviceReferenceDocuments)
                    .ThenInclude(document => document.ReferenceDocument)
                        .ThenInclude(type => type.ReferenceDocumentType)
                .ConditionalWhere (() => _criteria.GetById && _criteria.Id.HasValue, 
                    device => device.Id.Equals(_criteria.Id.Value))
                .ConditionalWhereContains(() => !_criteria.GetById &&
                    !string.IsNullOrWhiteSpace(_criteria.AssetName),
                    (_criteria.AssetName, device => device.AssetName))
                .AsNoTracking();

            return query.Select(entity => AssetMapping.MapToDeviceDto(entity));
        }
    }

    public class AssetCriteria : BaseFilterCriteria
    {
        public string AssetName { get; set; }

        public bool GetById { get; set; }
    }
}

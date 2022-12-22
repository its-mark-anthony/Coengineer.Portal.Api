using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IIoListQuery :
        IDbQuery2<IoListDto, IoListCriteria>
    { }

    public class IoListQuery :
        DbQueryBase2<IoListDto, IoListCriteria>,
        IIoListQuery
    {
        private EngineeringDbContext _context;
        public IoListQuery(
            EngineeringDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<IoListDto> BuildQuery()
        {
            // once dynamic querying was fixed
            _context = DbContext as EngineeringDbContext;
            var query = _context.Devices
                .Include(device => device.Tag)
                .Include(device => device.Type)
                    .ThenInclude(type => type.DeviceTypeIos)
                .Where(device => device.Type.DeviceTypeIos.Any())
                .ConditionalWhere(() => _criteria.ProjectId.HasValue,
                    device => device.ProjectId.Equals(_criteria.ProjectId.Value));

            return query
                .SelectMany(device => device.Type.DeviceTypeIos, (device, io) => new IoListDto
                {
                    ProjectId = device.ProjectId,
                    Package = device.Package,
                    Plc = device.PlcNumber,
                    Protocol = io.IoClassification,
                    ControlPanelNumber = device.ControlPanelNumber,
                    AssetId = device.Tag.AssetName,
                    Type = device.Type.Type,
                    IoType = io.IoType,
                    SignalDescription = io.IoDescription
                })
                .ConditionalWhereContains(
                    (() => !string.IsNullOrWhiteSpace(_criteria.Package),
                        _criteria.Package, io => io.Package),
                    (() => !string.IsNullOrWhiteSpace(_criteria.Plc),
                        _criteria.Plc, io => io.Plc),
                    (() => !string.IsNullOrWhiteSpace(_criteria.ControlPanelNumber),
                        _criteria.ControlPanelNumber, io => io.ControlPanelNumber),
                    (() => !string.IsNullOrWhiteSpace(_criteria.Protocol),
                        _criteria.Protocol, io => io.Protocol),
                    (() => !string.IsNullOrWhiteSpace(_criteria.AssetId),
                        _criteria.AssetId, io => io.AssetId),
                    (() => !string.IsNullOrWhiteSpace(_criteria.Type),
                        _criteria.Type, io => io.Type),
                    (() => !string.IsNullOrWhiteSpace(_criteria.IoType),
                        _criteria.IoType, io => io.IoType),
                    (() => !string.IsNullOrWhiteSpace(_criteria.SignalDescription),
                        _criteria.SignalDescription, io => io.SignalDescription)
                )
                .OrderBy(ord => ord.AssetId).ThenBy(nxt => nxt.IoType);
        }

    }

    public class IoListCriteria : BaseFilterCriteria
    {
        public Guid? ProjectId { get; set; }

        public string Package { get; set; }

        public string Plc { get; set; }

        public string Protocol { get; set; }

        public string ControlPanelNumber { get; set; }

        public string AssetId { get; set; }

        public string Type { get; set; }

        public string IoType { get; set; }

        public string SignalDescription { get; set; }

        public string AssetIo { get; set; }
    }
}

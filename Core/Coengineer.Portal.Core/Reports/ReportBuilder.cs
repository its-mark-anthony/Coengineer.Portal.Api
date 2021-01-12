using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class ReportBuilder<TEntity>
        where TEntity : new()
    {
        private readonly IEnumerable<TEntity> _entities;

        public ReportBuilder(IEnumerable<TEntity> entities)
        {
            _entities = entities;
        }
        public ReportBuilder(TEntity entity)
        {
            _entities = new List<TEntity>() { entity };
        }

        public TEntity BuildReportEntity(ReportDetailsDto report)
        {
            TEntity reportEntity = new TEntity();

            var entityColumns = typeof(TEntity).GetProperties();
            var reportManager = new ReportsManager<TEntity>(_entities);

            foreach (var entityColumn in entityColumns)
            {
                var reportColumn = report.ReportColumnGroups
                    .Select(reportColumnGroup => reportColumnGroup.ReportColumns)
                    .SelectMany(reportColumns => reportColumns)
                    .FirstOrDefault(reportColumn =>
                        reportColumn.Column.Field.Equals(entityColumn.Name, StringComparison.OrdinalIgnoreCase));
                if (reportColumn == null) {
                    entityColumn.SetValue(reportEntity, null);
                }
                else
                {
                    entityColumn.SetValue(
                        reportEntity,
                        reportManager.GetFactory(reportColumn.Operator).GetValue(entityColumn.Name));
                }
            }

            return reportEntity;
        }

        public TEntity BuildReportEntity(IEnumerable<KeyValuePair<string, DataOperator>> fields)
        {
            TEntity reportEntity = new TEntity();

            var reportManager = new ReportsManager<TEntity>(_entities);
            foreach (var field in fields)
            {
                var property = typeof(TEntity).GetProperty(field.Key.ToPascalCase());
                if (property == null)
                    continue;

                property.SetValue(
                    reportEntity,
                    reportManager.GetFactory(field.Value).GetValue(field.Key.ToPascalCase()));
            }

            return reportEntity;
        }
    }
}

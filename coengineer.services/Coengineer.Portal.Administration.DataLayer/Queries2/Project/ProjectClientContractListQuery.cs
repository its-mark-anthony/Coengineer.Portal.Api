using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectClientContractListQuery :
        IDbQuery2<ProjectClientContractDto, ProjectClientContractListCriteria>
    { }

    public class ProjectClientContractListQuery :
        DbQueryBase2<ProjectClientContractDto, ProjectClientContractListCriteria>,
        IProjectClientContractListQuery
    {
        private readonly IMapper _mapper;

        public ProjectClientContractListQuery(
            AdministrationDbContext dbContext,
            IMapper mapper)
            : base(dbContext)
        { _mapper = mapper; }

        protected override IQueryable<ProjectClientContractDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.ProjectClientEngagementContracts
                .Include(contract => contract.ClientEngagement)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    contract => contract.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.ProjectId.HasValue,
                    contract => contract.ClientEngagement.ProjectId.Equals(_criteria.ProjectId.Value))
                .ConditionalWhere(() => !_criteria.Statuses.IsNullOrEmpty(),
                    contract => _criteria.Statuses.Contains(contract.Status))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.ReferenceNo) ||
                    !string.IsNullOrWhiteSpace(_criteria.Description),
                    (_criteria.ReferenceNo, contract => contract.ReferenceNo),
                    (_criteria.Description, contract => contract.Description));

            return query
                .OrderBy(entity => entity.ClientEngagement.CreatedOn)
                .Select(entity => new ProjectClientContractDto
                {
                    Id = entity.Id,
                    ClientEngagementId = entity.ClientEngagementId,
                    ReferenceNo = entity.ReferenceNo,
                    Description = entity.Description,
                    ContractDate = entity.ContractDate,
                    CompletionDate = entity.CompletionDate,
                    Status = entity.Status,
                    RetentionType = entity.RetentionType,
                    LiquidatedDamages = entity.LiquidatedDamages,
                    ContractValue = entity.ContractValue,
            });
        }
    }

    public class ProjectClientContractListCriteria : BaseFilterCriteria
    {
        public string ReferenceNo { get; set; }
        public string Description { get; set; }
        public Guid? ProjectId { get; set; }
        public IEnumerable<ActionStatus> Statuses { get; set; }
    }
}

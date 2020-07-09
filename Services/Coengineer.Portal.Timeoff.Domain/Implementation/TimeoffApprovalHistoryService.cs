using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Timeoff.DataLayer;

namespace Coengineer.Portal.Timeoff.Service
{
    public class TimeoffApprovalHistoryService : EntityServiceBase<TimeoffDbContext,
        TimeoffApprovalHistory,
        TimeoffApprovalHistoryDto,
        TimeoffApprovalHistoryDetailsDto,
        TimeoffApprovalHistoryCreateDto,
        TimeoffApprovalHistoryUpdateDto>, ITimeoffApprovalHistoryService
    {
        public TimeoffApprovalHistoryService(
            TimeoffDbContext context,
            IMapper mapper) : base(context, mapper) { }
    }
}

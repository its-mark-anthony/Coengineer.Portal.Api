using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Api
{
    public class ClientProfile : Profile
    {
        public ClientProfile()
        {
            CreateMap<ClientsCriteriaDto, ClientQueryCriteria>(MemberList.Destination);
            CreateMap<ClientCreateDto, ClientCreateCommandModel>(MemberList.Destination);
            CreateMap<ClientUpdateDto, ClientUpdateCommandModel>(MemberList.Destination);
        }
    }
}

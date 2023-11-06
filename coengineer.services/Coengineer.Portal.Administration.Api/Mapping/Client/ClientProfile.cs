using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;

namespace Coengineer.Portal.Administration.Api
{
    public class ClientProfile : Profile
    {
        public ClientProfile()
        {
            CreateMap<ClientsCriteriaDto, ClientQueryCriteria>(MemberList.Destination);
            //CreateMap<ClinetCreateDto, ClientCreateCommandModel>(MemberList.Destination);
        }
    }
}

using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Api
{
    public class AttachmentProfile : Profile
    {
        public AttachmentProfile()
        {
            CreateMap<AttachmentsCriteriaDto, AttachmentListCriteria>(MemberList.Destination);
            CreateMap<AttachmentUploadDto, AttachmentSaveCommandModel>(MemberList.Destination);
        }
    }
}

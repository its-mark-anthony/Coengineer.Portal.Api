using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Api
{
    public class AttachmentProfile : Profile
    {
        public AttachmentProfile()
        {
            CreateMap<Attachment, AttachmentDto>(MemberList.Destination).ReverseMap();

            CreateMap<Attachment, AttachmentUploadDto>(MemberList.Destination).ReverseMap();
            CreateMap<AttachmentSaveDto, AttachmentDto>(MemberList.Destination).ReverseMap();
            CreateMap<AttachmentUploadJobDto, AttachmentUploadDto>(MemberList.Destination).ReverseMap();

            CreateMap<Attachment, AttachmentRequestDto> (MemberList.Destination).ReverseMap();

        }
    }
}

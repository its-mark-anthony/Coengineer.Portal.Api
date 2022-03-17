using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Api
{
    public class JobMappingProfile : Profile
    {
        public JobMappingProfile()
        {
            CreateMap<Job, JobDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.CompanyName,
                    opt => opt.MapFrom(source => source.Company.Name))
                .ReverseMap();
            CreateMap<Job, JobSaveDto>(MemberList.Destination).ReverseMap();

            CreateMap<JobTask, JobTaskDto>(MemberList.Destination).ReverseMap();
            CreateMap<JobTask, JobTaskSaveDto>(MemberList.Destination).ReverseMap();
        }
    }
}

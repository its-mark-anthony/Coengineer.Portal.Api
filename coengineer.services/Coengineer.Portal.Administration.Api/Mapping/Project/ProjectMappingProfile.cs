using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using System.Collections.Generic;
using System;

namespace Coengineer.Portal.Administration.Api
{
    public class ProjectMappingProfile : Profile
    {
        public ProjectMappingProfile()
        {
            CreateMap<ProjectsCriteriaDto, ProjectListCriteria>(MemberList.Destination)
                .ForMember(
                    destination => destination.ClientId,
                    opt => opt.MapFrom(source => source.CompanyId));

            CreateMap<ProjectCreateDto, ProjectCreateCommandModel>(MemberList.Destination)
                .ForMember(
                    destination => destination.ClientId,
                    opt => opt.MapFrom(source => source.CompanyId));

            CreateMap<ProjectUpdateDto, ProjectUpdateCommandModel>(MemberList.Destination)
                .ForMember(
                    destination => destination.ClientId,
                    opt => opt.MapFrom(source => source.CompanyId));

            CreateMap<ProjectCloneDto, ProjectCloneCommandModel>(MemberList.Destination)
                .ForMember(
                    destination => destination.ClientId,
                    opt => opt.MapFrom(source => source.CompanyId));

            CreateMap<ProjectPatchDto, Project>(MemberList.Destination).ForPatchableMembers();

            CreateMap<ProjectCashflowCriteriaDto, ProjectCashflowQueryFilter>(MemberList.Destination);
            CreateMap<ProjectUtilisationCriteriaDto, ProjectUtilisationQueryFilter>(MemberList.Destination);
            CreateMap<ProjectRevenueCriteriaDto, ProjectRevenueQueryFilter>(MemberList.Destination);
        }
    }
}

using AutoMapper;
using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Infrastructure.Mapping.BCM.CR
{
    public class BcmTeamMembersRoleProfile : Profile //BcmTeamMembersRole 
    {
        public BcmTeamMembersRoleProfile()
        {
            CreateMap<BcmTeamMembersRoleDto, BcmTeamMembersRole>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmTeamMembersRoleAddDto, BcmTeamMembersRole>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmTeamMembersRoleEditDto, BcmTeamMembersRole>().ReverseMap();
        }
    }
}

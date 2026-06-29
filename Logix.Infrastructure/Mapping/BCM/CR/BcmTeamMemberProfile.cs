using AutoMapper;
using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Infrastructure.Mapping.BCM.CR
{
    public class BcmTeamMemberProfile : Profile //BcmTeamMember 
    {
        public BcmTeamMemberProfile()
        {
            CreateMap<BcmTeamMemberDto, BcmTeamMember>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmTeamMemberAddDto, BcmTeamMember>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmTeamMemberEditDto, BcmTeamMember>().ReverseMap();
        }
    }
}

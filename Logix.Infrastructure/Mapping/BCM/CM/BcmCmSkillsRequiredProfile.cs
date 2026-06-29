using AutoMapper;
using Logix.Application.DTOs.BCM.CM;
using Logix.Domain.BCM.CM;

namespace Logix.Infrastructure.Mapping.BCM.CM
{
    public class BcmCmSkillsRequiredProfile : Profile
    {
        public BcmCmSkillsRequiredProfile()
        {
            CreateMap<BcmCmSkillsRequiredDto, BcmCmSkillsRequired>().ReverseMap();
            CreateMap<BcmCmSkillsRequiredAddDto, BcmCmSkillsRequired>().ReverseMap();
            CreateMap<BcmCmSkillsRequiredEditDto, BcmCmSkillsRequired>().ReverseMap();
        }
    }
}

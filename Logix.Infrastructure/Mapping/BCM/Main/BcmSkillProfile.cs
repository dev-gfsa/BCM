using AutoMapper;
using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Infrastructure.Mapping.BCM.Main
{
    public class BcmSkillProfile : Profile
    {
        public BcmSkillProfile()
        {
            //Mapping CreateDto To Entity
            CreateMap<BcmSkillDto, BcmSkill>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmSkillEditDto, BcmSkill>().ReverseMap();
        }
    }
}
